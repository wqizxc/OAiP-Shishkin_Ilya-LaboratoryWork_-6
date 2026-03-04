using System;
using System.Text;
using System.Windows;

namespace ShishkinIB_Laba6
{
    public partial class Task2 : Window
    {
        public Task2()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double sum = 0;
                StringBuilder details = new StringBuilder();
                details.AppendLine("Детали вычислений:");

                for (int a = 3; a <= 103; a++)
                {
                    double term = 1.0 / Math.Pow(2 * a, 2);
                    sum += term;

                    if (a <= 10 || a >= 100)
                    {
                        details.AppendLine($"a = {a}: 1/(2*{a})² = 1/{4 * a * a} = {term:F6}");
                    }
                    else if (a == 11)
                    {
                        details.AppendLine("...");
                    }
                }

                ResultTextBlock.Text = $"Сумма ряда = {sum:F10}";
                DetailsTextBlock.Text = details.ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}