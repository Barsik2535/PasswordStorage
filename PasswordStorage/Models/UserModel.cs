using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PasswordStorage.Models
{
    public class UserModel
    {
        [Key]
        public int Id { get; set; }
   
        public string Name { get; set; } = string.Empty;
     
        public string Password { get; set; } = string.Empty;
        public bool IsAdmin { get; set; } = false;
        public List<PasswordItem> Passwords { get; set; } = new();
     
        public string Salt { get; set; } = string.Empty;
    }
}
