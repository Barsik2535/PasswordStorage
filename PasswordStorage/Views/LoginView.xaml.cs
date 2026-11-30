using Microsoft.Extensions.DependencyInjection;
using PasswordStorage.Models;
using PasswordStorage.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PasswordStorage
{
    
    public partial class LoginView : UserControl
    {
        private readonly IEncrypt _encryptService;
        private readonly PasswordDbContext _context;
      
        public LoginView(IEncrypt encryptService, PasswordDbContext context)
        {

            _encryptService = encryptService;
            _context = context;
            InitializeComponent();
        }
        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_2(object sender, TextChangedEventArgs e)
        {

        }


        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пустые поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            UserModel? user = _context.Users.FirstOrDefault(u => u.Name == login);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string computedHash = _encryptService.ComputeHMAC256(password, user.Salt);

            if (computedHash == user.Password)
            {
                App.CurrentUserId = user.Id;
                UserSession.CurrentUser = user; // <-- СОХРАНЯЕМ ПОЛЬЗОВАТЕЛЯ В СЕССИЮ!

                MessageBox.Show($"Добро пожаловать, {user.Name}!", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                var mainWindow = (MainWindow)Application.Current.MainWindow;

                if (user.IsAdmin)
                {
                    mainWindow.NavigateTo<AdminView>(); // Сисадмин -> в админ-панель
                }
                else
                {
                    mainWindow.NavigateTo<AppView>();   // Сотрудник -> в режим просмотра
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Click2(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo<RegistrationView>();
        }

        // Отдельный обработчик для кнопки "Админ-панель"
        private void AdminButton_Click(object sender, MouseButtonEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и мастер-пароль администратора!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserModel? user = _context.Users.FirstOrDefault(u => u.Name == login);
            if (user == null || _encryptService.ComputeHMAC256(password, user.Salt) != user.Password)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!user.IsAdmin)
            {
                MessageBox.Show("Доступ запрещен: у этого аккаунта нет прав администратора!", "Доступ закрыт", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            App.CurrentUserId = user.Id;
            UserSession.CurrentUser = user;

            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo<AdminView>();
        }
    }
}
