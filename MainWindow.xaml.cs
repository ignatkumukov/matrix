using System;
using System.Data;
using System.Windows;

namespace Practical23
{
    public partial class MainWindow : Window
    {
        Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int[,] a = new int[15, 15];
            DataTable table = new DataTable();

            int max = int.MinValue;
            int maxRow = 0;

            for (int j = 0; j < 15; j++)
            {
                table.Columns.Add("Столбец " + (j + 1), typeof(int));
            }

            for (int i = 0; i < 15; i++)
            {
                DataRow row = table.NewRow();

                for (int j = 0; j < 15; j++)
                {
                    a[i, j] = random.Next(-100, 100);
                    row[j] = a[i, j];

                    if (i == j && a[i, j] > max)
                    {
                        max = a[i, j];
                        maxRow = i;
                    }
                }

                table.Rows.Add(row);
            }

            MatrixGrid.ItemsSource = table.DefaultView;

            string result = "Наибольший элемент главной диагонали: " + max;
            result += "\nНомер строки: " + (maxRow + 1);
            result += "\nЭлементы найденной строки: ";

            for (int j = 0; j < 15; j++)
            {
                result += a[maxRow, j] + " ";
            }

            ResultTextBox.Text = result;
        }
    }
}