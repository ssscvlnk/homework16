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

namespace homework16
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text;
            string ageText = AgeBox.Text;
            string password = PasswordBox.Password;
            if (name == "")
            {
                MessageBox.Show("Введите имя");
                return;
            }
            if (ageText == "")
            {
                MessageBox.Show("Введите возраст");
                return;
            }
            int age;
            if (!int.TryParse(ageText, out age))
            {
                MessageBox.Show("Возраст должен быть числом");
                return;
            }
            if (age < 1 || age > 120)
            {
                MessageBox.Show("Возраст должен быть от 1 до 120");
                return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов");
                return;
            }
            MessageBox.Show("Регистрация успешна!");
        }
    }
}