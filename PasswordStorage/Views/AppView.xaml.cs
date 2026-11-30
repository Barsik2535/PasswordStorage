using PasswordStorage.Models;
using PasswordStorage.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Windows.Networking.NetworkOperators;

namespace PasswordStorage
{
    public partial class AppView : UserControl
    {
        public AppView()
        {
            InitializeComponent();
            LoadUserCredentials();
        }

        private void LoadUserCredentials()
        {
            var user = UserSession.CurrentUser;
            if (user == null) return;

            WelcomeTextBlock.Text = $"Сотрудник: {user.Name}";
            PasswordsContainer.Children.Clear();

            using var db = new PasswordDbContext();
            var myPasswords = db.PasswordsE.Where(p => p.UserId == user.Id).ToList();

            if (myPasswords.Count == 0)
            {
                EmptyStateText.Visibility = Visibility.Visible;
                return;
            }

            EmptyStateText.Visibility = Visibility.Collapsed;

            foreach (var model in myPasswords)
            {
                PasswordsContainer.Children.Add(CreatePasswordCard(model));
            }
        }

      
        private Border CreatePasswordCard(PasswordModel model)
        {
            var card = new Border
            {
                Background = Brushes.White,
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E6ED")),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Margin = new Thickness(0, 0, 0, 12),
                Padding = new Thickness(20, 15, 20, 15)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            
            var servicePanel = CreateTextBlockPair("СЕРВИС", model.ServiceName, 18, true, "#1A237E");
            Grid.SetColumn(servicePanel, 0);
            grid.Children.Add(servicePanel);

            
            var loginPanel = CreateTextBlockPair("ЛОГИН", model.Login, 16, false, "#263238");
            Grid.SetColumn(loginPanel, 1);
            grid.Children.Add(loginPanel);

           
            var descPanel = CreateTextBlockPair("ПРИМЕЧАНИЕ", model.Description ?? string.Empty, 14, false, "#546E7A");
            descPanel.Margin = new Thickness(10, 0, 10, 0);
            Grid.SetColumn(descPanel, 2);
            grid.Children.Add(descPanel);

           
            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };

            
            var copyLoginBtn = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ECEFF1")),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = "Логин",
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#37474F")),
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            copyLoginBtn.MouseLeftButtonUp += (s, e) =>
            {
                Clipboard.SetText(model.Login);
                MessageBox.Show("Корпоративный логин скопирован!", "Буфер обмена", MessageBoxButton.OK, MessageBoxImage.Information);
            };


            var copyPassBtn = new Border
            {
                Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3F51B5")),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16, 8, 16, 8),
                Cursor = Cursors.Hand,
                Child = new TextBlock
                {
                    Text = "Скопировать пароль",
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            ButtonHelper.SetIsAnimated(copyPassBtn, true);
            copyPassBtn.MouseLeftButtonUp += (s, e) => CopyPassword(model);

            buttonsPanel.Children.Add(copyLoginBtn);
            buttonsPanel.Children.Add(copyPassBtn);
            Grid.SetColumn(buttonsPanel, 3);
            grid.Children.Add(buttonsPanel);

            card.Child = grid;
            return card;
        }

        private StackPanel CreateTextBlockPair(string label, string value, double valueSize, bool isBold, string colorHex)
        {
            var panel = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            panel.Children.Add(new TextBlock
            {
                Text = label,
                FontSize = 11,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#90A4AE"))
            });
            panel.Children.Add(new TextBlock
            {
                Text = value,
                FontSize = valueSize,
                FontWeight = isBold ? FontWeights.SemiBold : FontWeights.Normal,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(colorHex)),
                TextWrapping = TextWrapping.Wrap
            });
            return panel;
        }

        private void CopyPassword(PasswordModel model)
        {
            var crypto = new EncryptService();
            try
            {
                crypto.UnlockCorporate(model.Salt);
                string decrypted = crypto.DecryptPassword(model.EncryptedPassword, model.Iv);
                Clipboard.SetText(decrypted);
                MessageBox.Show("Пароль скопирован в буфер обмена!", "Безопасность", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расшифровки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                crypto.Lock();
            }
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