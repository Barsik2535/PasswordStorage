using PasswordStorage.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PasswordStorage.Services
{
    public static class UserSession
    {
        public static UserModel? CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.IsAdmin ?? false;

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
