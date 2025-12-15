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

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<Person> people = new List<Person>();

            for (int i = 1; i <= 10; i++)
            {
                people.Add(new Person(
                    "Person",
                    i.ToString(),
                    "050-123456" + i,
                    $"people{i}.jpg"
                ));
            }

            foreach (Person p in people)
            {
                PersonUserControl uc = new PersonUserControl(p);
                spPersons.Children.Add(uc);
            }
        }
    }
}