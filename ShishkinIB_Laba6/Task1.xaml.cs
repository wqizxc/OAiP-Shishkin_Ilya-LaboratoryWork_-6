using System;
using System.Windows;

namespace ShishkinIB_Laba6
{
    public partial class Task1 : Window
    {
        private const double MAX_VALUE = 1e6; 
        private const double MIN_VALUE = -1e6; 

        public Task1()
        {
            InitializeComponent();
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!double.TryParse(Number1TextBox.Text, out double num1))
                    throw new ArgumentException("Ошибка: Первое число введено некорректно");
                if (!double.TryParse(Number2TextBox.Text, out double num2))
                    throw new ArgumentException("Ошибка: Второе число введено некорректно");
                if (!double.TryParse(Number3TextBox.Text, out double num3))
                    throw new ArgumentException("Ошибка: Третье число введено некорректно");

                if (Math.Abs(num1) > MAX_VALUE)
                    throw new ArgumentException($"Ошибка: Первое число превышает допустимый предел ({MAX_VALUE:N0})");
                if (Math.Abs(num2) > MAX_VALUE)
                    throw new ArgumentException($"Ошибка: Второе число превышает допустимый предел ({MAX_VALUE:N0})");
                if (Math.Abs(num3) > MAX_VALUE)
                    throw new ArgumentException($"Ошибка: Третье число превышает допустимый предел ({MAX_VALUE:N0})");

                if (double.IsInfinity(num1) || double.IsInfinity(num2) || double.IsInfinity(num3))
                    throw new ArgumentException("Ошибка: Число слишком большое (бесконечность)");

                double[] numbers = { num1, num2, num3 };
                double[] results = new double[3];

                for (int i = 0; i < 3; i++)
                {
                    if (numbers[i] > 0)
                    {
                        if (numbers[i] > Math.Sqrt(double.MaxValue))
                            throw new ArgumentException($"Ошибка: Число {numbers[i]:F2} слишком большое для возведения в квадрат");
                        results[i] = Math.Pow(numbers[i], 2);
                    }
                    else if (numbers[i] < 0)
                    {
                        if (Math.Abs(numbers[i]) > Math.Pow(double.MaxValue, 0.25))
                            throw new ArgumentException($"Ошибка: Число {numbers[i]:F2} слишком большое для возведения в 4-ю степень");
                        results[i] = Math.Pow(numbers[i], 4);
                    }
                    else
                    {
                        results[i] = 0;
                    }
                    if (double.IsInfinity(results[i]) || double.IsNaN(results[i]))
                        throw new ArgumentException("Ошибка: Произошло переполнение при вычислениях");
                }

                ResultTextBlock.Text = $"Исходные числа: {num1:F2}, {num2:F2}, {num3:F2}\n" +
                                       $"Результаты: {results[0]:F2}, {results[1]:F2}, {results[2]:F2}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}