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
    /// Interaction logic for Member.xaml
    /// </summary>
    public partial class Member : Window
    {
        LibraryDbEntities context=new LibraryDbEntities();
        User username;
        Book selectedbook;
        public Member(User user)
        {
            InitializeComponent();
            username= user;
            labelName.Content = username.FullName;
            loadbooks();
        }

        private void loadbooks()
        {
            dgreading.ItemsSource=context.Books.Where
                (s=>s.UserId==username.UserId && s.Status!="Returned").ToList();
            dgReturned.ItemsSource = context.Books.Where
                (s => s.UserId == username.UserId && s.Status == "Returned").ToList();


        }
        private void dgpending_selection(object sender, SelectionChangedEventArgs e)
        {

            if(dgreading.SelectedItem==null)
            {
                return;
            }
            selectedbook= dgreading.SelectedItem as Book;
            txtbookid.Text=selectedbook.BookId.ToString();
            cmStatus.Text = selectedbook.Status;
        }


        private void saveclick(object sender, RoutedEventArgs e)
        {
            if (selectedbook == null)
            {
                return;
            }
            selectedbook.Status=cmStatus.Text;
            context.SaveChanges();
            loadbooks();
            txtbookid.Clear();
            cmStatus.SelectedIndex = -1;
            MessageBox.Show("Saved");
        }
    }
}
