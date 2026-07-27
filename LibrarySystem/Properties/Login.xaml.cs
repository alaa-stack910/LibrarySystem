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
using System.Windows.Shapes;

namespace LibrarySystem.Properties
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        LibraryDbEntities context=new LibraryDbEntities();
        User user;
        Book book;
        public Login()
        {
            InitializeComponent();
        }

        private void login(object sender, RoutedEventArgs e)
        {
            string username=txtusername.Text.Trim();    
            string password=txtpassword.Password.Trim();

            if (username == "")
            {
                MessageBox.Show("enter username");
            }
            if (password == "")
            {
                MessageBox.Show("enter password");
            }

            user = context.Users.FirstOrDefault
                (s => s.UserName == username && s.Password == password);

            if(user==null)
            {
                return;
            }
            if(user.Role== "Librarian")
            {
                Librarian l=new Librarian(user);

                l.Show();
                MessageBox.Show("Librarian");
                this.Close();
            }
            else
            {
Member m= new Member(user);
                m.Show();
                MessageBox.Show("Member");

                this.Close();
            }

        }
    }

   //yyyyyyyyyyyyyyyyyyyyyyyyyyy
   //mmmmmmmmmmmmmmmmmmm
   //zzzzzzzzzzzzzzzzzzzzz
}
