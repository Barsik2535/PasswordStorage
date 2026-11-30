using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PasswordStorage.Models
{
    public class PasswordModel
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int UserId {  get; set; }
        [Required]
        public string Login { get; set; } = string.Empty;
        [Required]
        public string ServiceName { get; set; }= string.Empty;
        [Required]
        public string EncryptedPassword { get; set; }=string.Empty;
        [Required]
        public string Iv { get; set; } = string.Empty;//вектор шифрования для AES
        public string Description { get; set; } = string.Empty;
        public string Salt { get; set; } = string.Empty;

    }
}
