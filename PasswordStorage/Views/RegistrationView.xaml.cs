using Microsoft.Extensions.DependencyInjection;
using PasswordStorage.Models;

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PasswordStorage
{
    
    public partial class RegistrationView : UserControl
    {
        private readonly IEncrypt _encryptService;
        private readonly PasswordDbContext _context;
        public RegistrationView(IEncrypt encryptService, PasswordDbContext dbContext)
        {
            _context = dbContext;
            _encryptService=encryptService;
            InitializeComponent();
        }
        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();//удалим все пробелы

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пустые поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            bool userExist = _context.Users.Any(u => u.Name == login);
            if (userExist)
            {
                MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            string salt = _encryptService.GenerateSalt();
            string hashedPassword = _encryptService.ComputeHMAC256(password, salt);

            UserModel model = new UserModel()
            {
                Name = login,
                Password = hashedPassword,
                Salt = salt
            };

            _context.Users.Add(model);
            _context.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);


            LoginTextBox.Clear();
            PasswordTextBox.Clear();
        }



        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_2(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo<LoginView>();

        }
    }
}
