using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ShishkinIB_Laba6
{
    public partial class Task4 : Window
    {
        private double[,] originalMatrix;
        private double[,] resultMatrix;
        private int rows, cols;

        public Task4()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(RowsTextBox.Text, out rows) || rows <= 0)
                    throw new ArgumentException("Количество строк должно быть положительным целым числом");
                if (!int.TryParse(ColsTextBox.Text, out cols) || cols <= 0)
                    throw new ArgumentException("Количество столбцов должно быть положительным целым числом");

                Random rand = new Random();
                originalMatrix = new double[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        originalMatrix[i, j] = Math.Round(rand.NextDouble() * 100, 2);
                    }
                }

                DisplayMatrix(originalMatrix, OriginalMatrixGrid);
                InfoTextBlock.Text = $"Сгенерирована матрица {rows}×{cols}";
                SwapButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SwapButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (originalMatrix == null)
                    throw new InvalidOperationException("Сначала сгенерируйте матрицу");

                resultMatrix = (double[,])originalMatrix.Clone();

                double minValue = double.MaxValue;
                double maxValue = double.MinValue;
                int minRow = 0, maxRow = 0;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (originalMatrix[i, j] < minValue)
                        {
                            minValue = originalMatrix[i, j];
                            minRow = i;
                        }
                        if (originalMatrix[i, j] > maxValue)
                        {
                            maxValue = originalMatrix[i, j];
                            maxRow = i;
                        }
                    }
                }

                int minCount = 0, maxCount = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (Math.Abs(originalMatrix[i, j] - minValue) < 0.001) minCount++;
                        if (Math.Abs(originalMatrix[i, j] - maxValue) < 0.001) maxCount++;
                    }
                }

                if (minCount > 1 || maxCount > 1)
                {
                    InfoTextBlock.Text = "Предупреждение: Найдено несколько элементов с минимальным или максимальным значением";
                }

                if (minRow != maxRow)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        double temp = resultMatrix[minRow, j];
                        resultMatrix[minRow, j] = resultMatrix[maxRow, j];
                        resultMatrix[maxRow, j] = temp;
                    }
                }

                DisplayMatrix(resultMatrix, ResultMatrixGrid);
                InfoTextBlock.Text = $"Строки поменяны местами. Мин. элемент: {minValue:F2} (строка {minRow + 1}), Макс. элемент: {maxValue:F2} (строка {maxRow + 1})";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayMatrix(double[,] matrix, DataGrid dataGrid)
        {
            dataGrid.Columns.Clear();

            var indexColumn = new DataGridTextColumn
            {
                Header = "Строка",
                Binding = new Binding("Index"),
                Width = 60
            };
            dataGrid.Columns.Add(indexColumn);

            for (int j = 0; j < cols; j++)
            {
                var column = new DataGridTextColumn
                {
                    Header = $"Колонка {j + 1}",
                    Binding = new Binding($"Values[{j}]"),
                    Width = 80
                };
                dataGrid.Columns.Add(column);
            }

            var rowsCollection = new ObservableCollection<MatrixRow>();
            for (int i = 0; i < rows; i++)
            {
                var row = new MatrixRow { Index = i + 1 };
                for (int j = 0; j < cols; j++)
                {
                    row.Values.Add(matrix[i, j]);
                }
                rowsCollection.Add(row);
            }

            dataGrid.ItemsSource = rowsCollection;
        }
    }

    public class MatrixRow
    {
        public int Index { get; set; }
        public ObservableCollection<double> Values { get; set; } = new ObservableCollection<double>();
    }
}