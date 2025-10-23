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

namespace HomeWork
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<string> list = new List<string>() { "Hello World", "World Hello", "C# Hello" };

        public MainWindow()
        {
            InitializeComponent();
        }
        public string randomString()
        {
            Random random = new Random();
            int r = random.Next(0, list.Count);
            return list[r];
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string item = randomString();
            LabelText.Content = item;

        }
    }
}