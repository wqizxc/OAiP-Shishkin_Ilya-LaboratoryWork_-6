using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace ShishkinIB_Laba6
{
    public partial class Task5 : Window
    {
        private int[,] originalMatrix;
        private int[,] reflectedMatrix;
        private int rows, cols;

        public Task5()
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

                originalMatrix = new int[rows, cols];
                Random rand = new Random();

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        originalMatrix[i, j] = rand.Next(0, 101);
                    }
                }

                DisplayMatrix(originalMatrix, OriginalMatrixGrid);
                InfoTextBlock.Text = $"Сгенерирована матрица {rows}×{cols} с случайными числами от 0 до 100";
                ReflectButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReflectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (originalMatrix == null)
                    throw new InvalidOperationException("Сначала сгенерируйте матрицу");

                reflectedMatrix = new int[rows, cols];

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        reflectedMatrix[i, j] = originalMatrix[rows - 1 - i, j];
                    }
                }

                DisplayMatrix(reflectedMatrix, ReflectedMatrixGrid);
                InfoTextBlock.Text = "Матрица отражена относительно горизонтальной оси";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DisplayMatrix(int[,] matrix, DataGrid dataGrid)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dataGrid.Columns.Clear();

            var indexColumn = new DataGridTextColumn
            {
                Header = "Строка",
                Binding = new Binding("RowIndex"),
                Width = 60
            };
            dataGrid.Columns.Add(indexColumn);

            for (int j = 0; j < cols; j++)
            {
                var column = new DataGridTextColumn
                {
                    Header = $"Кол {j + 1}",
                    Binding = new Binding($"Values[{j}]"),
                    Width = 60
                };
                dataGrid.Columns.Add(column);
            }

            var rowsCollection = new ObservableCollection<MatrixRowInt>();
            for (int i = 0; i < rows; i++)
            {
                var row = new MatrixRowInt { RowIndex = i + 1 };
                for (int j = 0; j < cols; j++)
                {
                    row.Values.Add(matrix[i, j]);
                }
                rowsCollection.Add(row);
            }

            dataGrid.ItemsSource = rowsCollection;
        }
    }

    public class MatrixRowInt
    {
        public int RowIndex { get; set; }
        public ObservableCollection<int> Values { get; set; } = new ObservableCollection<int>();
    }
}