using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Windows.Controls;

namespace PasswordStorage.Models
{
    public  class PasswordItem
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string EncryptedPassword { get; set; } = string.Empty; // сюда уже расшифрованный текст
        public string? Description { get; set; }
        public int UserId { get; set; }
        public UserModel? User { get; set; }
        public string Salt { get; set; } = string.Empty;
        public string Iv { get; set; } = string.Empty;
    

        //часть для ui
        [NotMapped]
        public TextBox? ServiceTextBoxRef { get; set; }
        [NotMapped]
        public TextBox? LoginTextBoxRef { get; set; }
        [NotMapped]
        public TextBox? PasswordTextBoxRef { get; set; }
    }
}
