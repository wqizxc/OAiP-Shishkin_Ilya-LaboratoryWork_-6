using System;
using System.Windows;

namespace ShishkinIB_Laba6
{
    public partial class Task6 : Window
    {
        public Task6()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(FirstNumberTextBox.Text, out double first))
                    throw new ArgumentException("Ошибка: Число (first) введено некорректно");
                if (!double.TryParse(SecondNumberTextBox.Text, out double second))
                    throw new ArgumentException("Ошибка: Степень (second) введена некорректно");

                PowerNumber powerNumber = new PowerNumber(first, second);
                double result = powerNumber.Power();

                ResultTextBlock.Text = $"{first} в степени {second} = {result:F4}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class PowerNumber
    {
        public double First { get; set; }
        public double Second { get; set; }

        public PowerNumber(double first, double second)
        {
            First = first;
            Second = second;
        }

        public double Power()
        {
            return Math.Pow(First, Second);
        }
    }
}