using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FinFlow
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ButtonAddTransaction_Click(object sender, RoutedEventArgs e)
        {

        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
        private void TextBoxAmount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {

            TextBox textBox = sender as TextBox;
            string newText = textBox.Text + e.Text;


            e.Handled = !IsValidDecimalInput(newText);
        }

        private bool IsValidDecimalInput(string input)
        {

            if (string.IsNullOrEmpty(input))
                return true;


            if (decimal.TryParse(input, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture, out decimal result))
            {

                if (input.Contains(",") || input.Contains("."))
                {
                    string[] parts = input.Split(',', '.');
                    if (parts.Length > 1 && parts[1].Length > 2)
                        return false;
                }
                return true;
            }
            return false;
        }


        private void TextBoxAmount_PreviewKeyDown(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Tab ||
                e.Key == Key.Left || e.Key == Key.Right)
            {
                return;
            }


            if (!((e.Key >= Key.D0 && e.Key <= Key.D9) ||
                  (e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9) ||
                  e.Key == Key.Decimal || e.Key == Key.OemComma))
            {
                e.Handled = true;
            }
        }
    }
}
ssssssss