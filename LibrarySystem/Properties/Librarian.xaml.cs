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

using System.Data.Entity;
namespace LibrarySystem.Properties
{
    /// <summary>
    /// Interaction logic for Librarian.xaml
    /// </summary>
    public partial class Librarian : Window
    {
        LibraryDbEntities context = new LibraryDbEntities();
        User user;
        Book selectedBook;
        public Librarian(User u)
        {
            InitializeComponent();
            user = u;
            loadmembers();

            loadbooks();

        }

        private void loadbooks()
        {
            dgbooks.ItemsSource = context.Books.Include(s => s.User).ToList();
        }

        private void loadmembers()
        {
            cmMember.ItemsSource = context.Users.Where(s => s.Role == "Member").ToList();
        }

        private void addclick(object sender, RoutedEventArgs e)
        {
            Book book = new Book();
            book.Status = cmStatus.Text;
            book.Category=txtCategory.Text;
            book.Author=txtAuthor.Text;
            book.UserId=(int)cmMember.SelectedValue;
            book.Title=txtTitle.Text;
            context.Books.Add(book);
            context.SaveChanges();
            loadbooks();
            clearControl();
            MessageBox.Show("Added");

        }


        private void updateclick(object sender, RoutedEventArgs e)
        {


            if(selectedBook==null)
            {
                return;
            }
            selectedBook.Status = cmStatus.Text;
            selectedBook.Category = txtCategory.Text;
            selectedBook.Author = txtAuthor.Text;
            selectedBook.UserId = (int)cmMember.SelectedValue;
            selectedBook.Title=txtTitle.Text;
            context.SaveChanges();
            loadbooks();
            clearControl();
            MessageBox.Show("Updated");

        }


        private void dgbooks_selection(object sender, SelectionChangedEventArgs e)
        {


            if (dgbooks.SelectedItem == null)
            {
                return;
            }
            selectedBook = dgbooks.SelectedItem as Book;
            txtCategory.Text= selectedBook.Category ;
            txtAuthor.Text= selectedBook.Author ;
           cmMember.SelectedValue= selectedBook.UserId ;
            txtBookid.Text=selectedBook.BookId.ToString() ;
            txtTitle.Text=selectedBook.Title ;
            foreach(ComboBoxItem item in cmStatus.Items)
            {
                if (item.Content.ToString() == selectedBook.Status)
                {
                    cmStatus.SelectedItem = item;
                    break;
                }
            }
             
        }

        private void deleteclick(object sender, RoutedEventArgs e)
        {


            if (selectedBook == null)
            {
                return;
            }
            context.Books.Remove(selectedBook);
            context.SaveChanges();
            loadbooks();
            clearControl();
            MessageBox.Show("Deleted");

        }


        private void clearControl()
        {
            selectedBook = null;    
            txtAuthor.Clear();
            txtBookid.Clear();
            txtCategory.Clear();
            txtTitle.Clear();
            cmMember.SelectedIndex = -1;
            cmMember.SelectedIndex = -1;
        }

    }
}
