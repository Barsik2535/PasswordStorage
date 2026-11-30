using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PasswordStorage
{   public interface IEncrypt
    {
        string GenerateSalt();
        string ComputeHMAC256(string password, string salt);
        EncryptionResult EncryptPassword(string plainPassword);
        string DecryptPassword(string encryptedPassword, string ivStr);
        void Unlock(string masterPassword, byte[] kdfSalt);
        void Lock();
        void UnlockCorporate(string base64Salt);
    }
    public class EncryptService : IEncrypt
    {
        private byte[]? _encryptionKey;
        private const string CorporateMasterSecret = "Corp_Master_Secret_Key_#987654";
        public string GenerateSalt()
        {
            byte[] bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes);
        }
        public void Unlock(string masterPassword, byte[] kdfSalt)
        {
            if(_encryptionKey is not null)
            {
                CryptographicOperations.ZeroMemory(_encryptionKey);//затираем ключ на случай если метод вызвали повторно
            }
            _encryptionKey = Rfc2898DeriveBytes.Pbkdf2(
                password: masterPassword,
                salt: kdfSalt,
                iterations: 210_000,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: 32);
        }
        public void Lock()
        {//полное обнуление ключа при выходе из приложения
            if ( _encryptionKey is not null)
            {
                CryptographicOperations.ZeroMemory(_encryptionKey);
                _encryptionKey= null;
            }
        }
        public string ComputeHMAC256(string password, string salt)
        {
            byte[] key = Convert.FromBase64String(salt);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

            using (var hmac = new HMACSHA256(key))
            {
                byte[] hashbytes = hmac.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashbytes);
            }
        }
        public void UnlockCorporate(string base64Salt)
        {
            byte[] saltBytes = Convert.FromBase64String(base64Salt);
            Unlock(CorporateMasterSecret, saltBytes);
        }
        public EncryptionResult EncryptPassword(string plainPassword )
        {   
            using(Aes aes= Aes.Create())//опять же, using для отчистки экземпляра
            {
                var key = _encryptionKey ?? throw new InvalidOperationException("сначала unlock()");

                aes.Key = key;
                aes.GenerateIV();

                ICryptoTransform encryptor=aes.CreateEncryptor(aes.Key, aes.IV);

                //получается некая матрёшка из экземпляров
                //но других вариантов (безопасных) и нет. По крайней мере с библиотеками, а не костылями

                using (MemoryStream ms = new MemoryStream())//собственно хранилище
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))//подключаем шифратор к хранилищу
                    {
                        using (StreamWriter sw = new StreamWriter(cs))//создаем поток с нашим шифрованием 
                        {
                            sw.Write(plainPassword);
                        }
                    }

                    return new EncryptionResult()
                    {
                        EncryptedText = Convert.ToBase64String(ms.ToArray()),
                        Iv=Convert.ToBase64String(aes.IV)
                    };
                }
            }
        }
        public string DecryptPassword(string encryptedPassword,  string ivStr)
        {
            var key = _encryptionKey ?? throw new InvalidOperationException("сначала unlock()");
            byte[] cipherText = Convert.FromBase64String(encryptedPassword);
            byte[] iv=Convert.FromBase64String(ivStr);

            using(Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV= iv;
                
                ICryptoTransform decryptor=aes.CreateDecryptor(aes.Key, aes.IV);    

                using(MemoryStream ms = new MemoryStream(cipherText))
                {
                    using(CryptoStream cs=new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    {
                        using(StreamReader sr= new StreamReader(cs))//все почти так же, но reader потому что читаем поток
                        {
                            return sr.ReadToEnd();
                        }
                    }
                }
            }
        }

    }
    public class EncryptionResult
    {
        public string EncryptedText { get; set; } = string.Empty;
        public string Iv { get; set; } = string.Empty; //вектор
    }
}
