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

namespace Prakt_16_turchanova
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<Student> student = new List<Student>();
        public MainWindow()
        {
            InitializeComponent();
            dgStudents.ItemsSource = student;
        }
        private void SortByName()
        {
            student = student.OrderBy(s => s.Name).ToList();
        }
        private void SortByGroup()
        {
            student = student.OrderBy(s => s.Group).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(input) && cmb_box.SelectedIndex != -1)
            {
                if (!student.Any(s => s.Name.ToLower() == input.ToLower()))
                {
                    student.Add(new Student { Name = input.ToUpper(), Group = $"{cmb_box.Text}" });
                    dgStudents.ItemsSource = null;
                    dgStudents.ItemsSource = student;
                    cmb_box.SelectedItem = null;
                    txtInput.Clear();
                }
                else
                {
                    MessageBox.Show("Такой студент уже есть", "Ошибка");
                }
            }
            else
            {
                MessageBox.Show("Внимание введите данные", "Ошибка");
            }
        }


        private void Delete_lst(object sender, RoutedEventArgs e)
        {
            student.Clear();
            dgStudents.ItemsSource = null;
            dgStudents.ItemsSource = student;
            MessageBox.Show("Список чист!", "Поздравляем");
        }

        private void Delete_st(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem != null)
            {
                Student selected = (Student)dgStudents.SelectedItem;
                student.Remove(selected);
                dgStudents.ItemsSource = null;
                dgStudents.ItemsSource = student;
                MessageBox.Show("Студент удален", "Поздравляем");
            }
            else
            {
                MessageBox.Show("Выберите студента", "Ошибка");
            }
        }

        private void Sort_N(object sender, RoutedEventArgs e)
        {
            SortByName();
            dgStudents.ItemsSource = student;
        }

        private void Sort_G(object sender, RoutedEventArgs e)
        {
            SortByGroup();
            dgStudents.ItemsSource = student;
        }

        private void Filt(object sender, RoutedEventArgs e)
        {
            lst_box.Items.Clear();
            if (cmbFilt.SelectedIndex != -1)
            {
                List<Student> fillStudents = student.Where(s => s.Group == cmbFilt.Text).ToList();
                for (int i = 0; i < fillStudents.Count; i++)
                {
                    lst_box.Items.Add(fillStudents[i].Name);
                }
            }
            else
            {
                MessageBox.Show("Выберите группу для фильтрации", "Ошибка");
            }
        }
    }
}