using System.Windows;

namespace ShishkinIB_Laba6
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        void task1(object s, RoutedEventArgs e) => new Task1().Show();
        void task2(object s, RoutedEventArgs e) => new Task2().Show();
        void task3(object s, RoutedEventArgs e) => new Task3().Show();
        void task4(object s, RoutedEventArgs e) => new Task4().Show();
        void task5(object s, RoutedEventArgs e) => new Task5().Show();
        void task6(object s, RoutedEventArgs e) => new Task6().Show();
    }
}