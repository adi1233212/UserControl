using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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


    public partial class PersonUserControl : UserControl
    {
        public PersonUserControl(Person p)
        {
            InitializeComponent();

            txtName.Text = p.Firstname + " " + p.Lastname;
            txtPhone.Text = p.Phone;

            imgPerson.Source = new BitmapImage(
                new Uri($"/Images/{p.Picname}", UriKind.Relative)
            );
        }
    }
}
