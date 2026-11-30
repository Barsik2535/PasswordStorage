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
using System.Windows.Shapes;

namespace PasswordStorage
{
 
        public partial class ConfirmPassword : Window
        {
            
            public string EnteredPassword { get; private set; } = string.Empty;

            public ConfirmPassword()
            {
                InitializeComponent();
                MasterPasswordBox.Focus(); 
            }

            
            private void OkButton_Click(object sender, RoutedEventArgs e)
            {
                
                EnteredPassword = MasterPasswordBox.Password;

                DialogResult = true; 
            }

            
            private void CancelButton_Click(object sender, RoutedEventArgs e)
            {
                DialogResult = false; 
            }
        }
    }


