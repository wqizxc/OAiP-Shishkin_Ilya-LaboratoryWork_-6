using System;
using System.Windows;
using System.Windows.Controls;

namespace ShishkinIB_Laba6
{
    public partial class Task3 : Window
    {
        int[] originalArray;
        int[] processedArray;

        public Task3()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int size = Convert.ToInt32(SizeTextBox.Text);
                if (size <= 0)
                {
                    MessageBox.Show("Размер должен быть положительным");
                    return;
                }
                originalArray = new int[size];
                Random rand = new Random();

                for (int i = 0; i < size; i++)
                {
                    originalArray[i] = rand.Next(1, 101);
                }
                OriginalArrayItems.ItemsSource = originalArray;
                InfoTextBlock.Text = "Массив создан";
            }
            catch
            {
                MessageBox.Show("Введите целое число");
            }
        }

        private void ProcessButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (originalArray == null)
                {
                    MessageBox.Show("Сначала создайте массив");
                    return;
                }
                processedArray = new int[originalArray.Length];
                for (int i = 0; i < originalArray.Length; i++)
                {
                    processedArray[i] = originalArray[i];
                }
                int count3 = 0, count5 = 0, count15 = 0;

                for (int i = 0; i < processedArray.Length; i++)
                {
                    int num = processedArray[i];

                    if (num % 15 == 0)
                    {
                        processedArray[i] = -3;
                        count15++;
                    }
                    else if (num % 3 == 0)
                    {
                        processedArray[i] = -1;
                        count3++;
                    }
                    else if (num % 5 == 0)
                    {
                        processedArray[i] = -2;
                        count5++;
                    }
                }
                ProcessedArrayItems.ItemsSource = processedArray;
                InfoTextBlock.Text = $"Кратных 3: {count3}, 5: {count5}, 15: {count15}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}