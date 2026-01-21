using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zadanie4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        int[,] matr;

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            matr = null;
            tbCol.Clear();
            tbRow.Clear();
            tbRez.Clear();
            dgMassiv.ItemsSource = null;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            bool f1 = int.TryParse(tbCol.Text, out int col);
            bool f2 = int.TryParse(tbRow.Text, out int row);
            if (f1 && f2 && col > 0)
            {
                matr = new int[col, row];
                Random random = new Random();
                for (int i = 0; i < col; i++)
                {
                    for (int j = 0; j < row; j++)
                    {
                        matr[i, j] = random.Next(-50, 50);
                    }
                }
                dgMassiv.ItemsSource = VisualArray.ToDataTable(matr).DefaultView;
            }
            else
            {
                MessageBox.Show("Неккоректный ввод! Введите корректные положительные числа!");
            }
        }

        private void btnCalc_Click(object sender, RoutedEventArgs e)
        {
            if (matr == null)
            {
                MessageBox.Show("Матрица не создана. Сначала создайте матрицу.");
                return;
            }
            tbRez.Text = zadanie.LastMaxRow(matr).ToString();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("4.Дана целочисленная матрица размера M * N.\r\n Найти номер последней из ее строк, содержащих\r\n максимальное количество одинаковых элементов. \r\nВариант 11.\r\nВыполнила: студентка ИСП - 31 Кирюшова В.");
        }

        private void dgMassiv_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            bool f1;
            int value;
            f1 = Int32.TryParse(((TextBox)e.EditingElement).Text, out value);
            if (f1 == true)
            {
                int indexColumn = e.Column.DisplayIndex;
                int indexRow = e.Row.GetIndex();
                matr[indexRow, indexColumn] = Convert.ToInt32(((TextBox)e.EditingElement).Text);

            }
            else
            {
                MessageBox.Show("Введите корректные значения");
            }
        }
    }
}