using PasswordStorage.Models;
using PasswordStorage.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Windows.Networking.NetworkOperators;

namespace PasswordStorage
{
    public partial class AdminView : UserControl
    {
        private UserModel? _selectedUser;
        private PasswordModel? _editingItem;

        public AdminView()
        {
            InitializeComponent();
            SetupDataGridColumns();
            LoadUsers();
        }

        // Настраиваем колонки таблицы в C# 
        private void SetupDataGridColumns()
        {
            PasswordsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Сервис / Ресурс",
                Binding = new Binding("ServiceName"),
                Width = 180
            });
            PasswordsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Корпоративный логин",
                Binding = new Binding("Login"),
                Width = 200
            });
            PasswordsDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Описание",
                Binding = new Binding("Description"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });
        }

        // Загрузка сотрудников в ListBox напрямую без биндинга
        private void LoadUsers()
        {
            UsersListBox.Items.Clear();

            using var db = new PasswordDbContext();
            var users = db.Users.Where(u => !u.IsAdmin).ToList();

            foreach (var user in users)
            {
                UsersListBox.Items.Add(new ListBoxItem
                {
                    Content = $"👤 {user.Name}",
                    Tag = user,
                    Padding = new Thickness(10, 8, 10, 8)
                });
            }
        }

      
        private void UsersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (UsersListBox.SelectedItem is ListBoxItem item && item.Tag is UserModel user)
            {
                _selectedUser = user;
                SelectedUserTitle.Text = $"Доступы сотрудника: {_selectedUser.Name}";
                ResetForm();
                LoadUserPasswords(_selectedUser.Id);
            }
        }

        private void LoadUserPasswords(int userId)
        {
            using var db = new PasswordDbContext();
         
            var passwords = db.PasswordsE.Where(p => p.UserId == userId).ToList();
            PasswordsDataGrid.ItemsSource = passwords;
        }

        private void PasswordsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _editingItem = PasswordsDataGrid.SelectedItem as PasswordModel;
            if (_editingItem == null) return;

            FormTitle.Text = "Редактирование выбранного доступа";
            NewServiceTextBox.Text = _editingItem.ServiceName;
            NewLoginTextBox.Text = _editingItem.Login;
            NewDescriptionTextBox.Text = _editingItem.Description;

            
            if (sender is Button btn && btn.DataContext is PasswordModel model)
            {
                var crypto = new EncryptService();
                try
                {
                    crypto.UnlockCorporate(model.Salt);
                    string decrypted = crypto.DecryptPassword(model.EncryptedPassword, model.Iv);
                    Clipboard.SetText(decrypted);
                }
                finally
                {
                    crypto.Lock();
                }
            }

            SaveButtonText.Text = "Сохранить изменения";
            DeleteButton.Visibility = Visibility.Visible;
            CancelEditButton.Visibility = Visibility.Visible;
        }

        
        private void SavePassword_Click(object sender, MouseButtonEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Сначала выберите сотрудника слева!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NewServiceTextBox.Text) || string.IsNullOrWhiteSpace(NewPasswordTextBox.Text))
            {
                MessageBox.Show("Поля 'Сервис' и 'Пароль' обязательны!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var crypto = new EncryptService();
            string salt = crypto.GenerateSalt();
           
                crypto.UnlockCorporate(salt);
            EncryptionResult encrypted = crypto.EncryptPassword(NewPasswordTextBox.Text.Trim());
                crypto.Lock();
            

            using var db = new PasswordDbContext();

            if (_editingItem == null)
            {
                
                var newEntry = new PasswordModel
                {
                    UserId = _selectedUser.Id,
                    ServiceName = NewServiceTextBox.Text.Trim(),
                    Login = NewLoginTextBox.Text.Trim(),
                    EncryptedPassword = encrypted.EncryptedText,
                    Iv = encrypted.Iv,
                    Description = NewDescriptionTextBox.Text.Trim(),
                    Salt = salt
                };
            
                db.PasswordsE.Add(newEntry);
            }
            else
            {
                
                var existing = db.PasswordsE.FirstOrDefault(p => p.Id == _editingItem.Id);
                if (existing != null)
                {
                    existing.ServiceName = NewServiceTextBox.Text.Trim();
                    existing.Login = NewLoginTextBox.Text.Trim();
                    existing.EncryptedPassword = encrypted.EncryptedText;
                    existing.Iv = encrypted.Iv;
                    existing.Description = NewDescriptionTextBox.Text.Trim();
                }
            }

            db.SaveChanges();
            ResetForm();
            LoadUserPasswords(_selectedUser.Id);
            MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

    
        private void DeletePassword_Click(object sender, MouseButtonEventArgs e)
        {
            if (_editingItem == null || _selectedUser == null) return;

            var result = MessageBox.Show($"Удалить доступ к '{_editingItem.ServiceName}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                using var db = new PasswordDbContext();
                var entry = db.PasswordsE.FirstOrDefault(p => p.Id == _editingItem.Id);
                if (entry != null)
                {
                    db.PasswordsE.Remove(entry);
                    db.SaveChanges();
                }

                ResetForm();
                LoadUserPasswords(_selectedUser.Id);
            }
        }

        private void ResetPassword_Click(object sender, MouseButtonEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите сотрудника слева!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string newPass = NewMasterPasswordTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Введите новый мастер-пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var crypto = new EncryptService();
            string salt = crypto.GenerateSalt();
            string hash = crypto.ComputeHMAC256(newPass, salt);

            using var db = new PasswordDbContext();
            var user = db.Users.FirstOrDefault(u => u.Id == _selectedUser.Id);
            if (user != null)
            {
                user.Password = hash;
        
                 user.Salt = salt;

                db.SaveChanges();
                NewMasterPasswordTextBox.Clear();
                MessageBox.Show($"Мастер-пароль для '{user.Name}' обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelEdit_Click(object sender, MouseButtonEventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            _editingItem = null;
            PasswordsDataGrid.SelectedItem = null;
            FormTitle.Text = "Выдать доступ к новому сервису";
            SaveButtonText.Text = "Выдать пароль";
            DeleteButton.Visibility = Visibility.Collapsed;
            CancelEditButton.Visibility = Visibility.Collapsed;

            NewServiceTextBox.Clear();
            NewLoginTextBox.Clear();
            NewPasswordTextBox.Clear();
            NewDescriptionTextBox.Clear();
        }

        private void Logout_Click(object sender, MouseButtonEventArgs e)
        {
            UserSession.Clear();
            App.CurrentUserId = 0;

            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateTo<LoginView>();

        }
    }
}