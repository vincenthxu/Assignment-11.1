using Data_Access;
using Microsoft.EntityFrameworkCore;
using Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace InventoryWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private CRUD crud;
        private Book newBook = new();
        private Book existingBook;
        public MainWindow(CRUD crud)
        {
            InitializeComponent();

            this.crud = crud;
            BookEntryGrid.DataContext = newBook;
            RenderView();
        }
        private void RenderView()
        {
            BookDataGrid.ItemsSource = crud.GetAllBooks();

            //// debugging
            //StringBuilder s = new();
            //foreach(var book in crud.GetAllBooks())
            //{
            //    s.AppendLine(JsonSerializer.Serialize(book));
            //}
            //MessageBox.Show(s.ToString());
        }
        private void AddBook(object sender, RoutedEventArgs e)
        {
            try
            {
                crud.AddBook(newBook);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                if (ex.InnerException != null)
                {
                    message += $"\n{ex.InnerException.Message}";
                }
                MessageBox.Show(message);
            }
            newBook = new();
            BookEntryGrid.DataContext = newBook;
            RenderView();
        }
        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            try
            {
                crud.UpdateBook(existingBook);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                if (ex.InnerException != null)
                {
                    message += $"\n{ex.InnerException.Message}";
                }
                MessageBox.Show(message);
            }
            AddButton.IsEnabled = true;
            UpdateButton.IsEnabled = false;
            ISBNTextBox.IsReadOnly = false;
            RenderView();
            newBook = new();
            BookEntryGrid.DataContext = newBook;
        }
        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var book = (sender as FrameworkElement)?.DataContext as Book;
            try
            {
                crud.DeleteBook(book);
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                if (ex.InnerException != null)
                {
                    message += $"\n{ex.InnerException.Message}";
                }
                MessageBox.Show(message);
            }
            RenderView();
            AddButton.IsEnabled = true;
            UpdateButton.IsEnabled = false;
            ISBNTextBox.IsReadOnly = false;
        }
        private void EditBook(object sender, RoutedEventArgs e)
        {
            existingBook = (sender as FrameworkElement)?.DataContext as Book;
            BookEntryGrid.DataContext = existingBook;
            AddButton.IsEnabled = false;
            UpdateButton.IsEnabled = true;
            ISBNTextBox.IsReadOnly = true;
        }
    }
}