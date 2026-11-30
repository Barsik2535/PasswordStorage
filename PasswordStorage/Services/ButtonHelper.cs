using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PasswordStorage
{
    public static class ButtonHelper
    {
        private static readonly Color BaseColor = (Color)ColorConverter.ConvertFromString("#3F51B5");
        private static readonly Color HoverColor = (Color)ColorConverter.ConvertFromString("#5C6BC0");
        private static readonly Color PressColor = (Color)ColorConverter.ConvertFromString("#303F9F");

        public static readonly DependencyProperty IsAnimatedProperty =
            DependencyProperty.RegisterAttached(
                "IsAnimated",
                typeof(bool),
                typeof(ButtonHelper),
                new PropertyMetadata(false, OnIsAnimatedChanged));
        public static bool GetIsAnimated(DependencyObject obj) => (bool)obj.GetValue(IsAnimatedProperty);
        public static void SetIsAnimated(DependencyObject obj, bool value) => obj.SetValue(IsAnimatedProperty, value);

        private static void OnIsAnimatedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if(d is Border border)
            {
                if ((bool)e.NewValue)
                {
                    border.MouseEnter += Border_MouseEnter;
                    border.MouseLeave += Border_MouseLeave;
                    border.PreviewMouseLeftButtonDown += Border_MouseDown;
                    border.PreviewMouseLeftButtonUp += Border_MouseUp;
                }
                else
                {
                    border.MouseEnter -= Border_MouseEnter;
                    border.MouseLeave -= Border_MouseLeave;
                    border.PreviewMouseLeftButtonDown -= Border_MouseDown;
                    border.PreviewMouseLeftButtonUp -= Border_MouseUp;
                }
            }
        }
        private static void Border_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                var anim = new ColorAnimation(HoverColor, TimeSpan.FromSeconds(0.2));
                border.Background = new SolidColorBrush(BaseColor);
                border.Background.BeginAnimation(SolidColorBrush.ColorProperty, anim);
            }
        }

        // Анимация ухода мыши (0.2 сек)
        private static void Border_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Border border)
            {
                var anim = new ColorAnimation(BaseColor, TimeSpan.FromSeconds(0.2));
                border.Background = new SolidColorBrush(HoverColor);
                border.Background.BeginAnimation(SolidColorBrush.ColorProperty, anim);
            }
        }

        // Затемнение при клике
        private static void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(PressColor);
            }
        }
        private static void Border_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background = new SolidColorBrush(HoverColor);
            }
        }

    }
}
