using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Person
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Phone { get; set; }
        public string Picname { get; set; }

        public Person(string firstname, string lastname, string phone, string picname)
        {
            Firstname = firstname;
            Lastname = lastname;
            Phone = phone;
            Picname = picname;
        }
    }
}
