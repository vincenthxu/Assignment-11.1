using Microsoft.EntityFrameworkCore;
using Database;
using Models;

namespace Data_Access
{
    public class CRUD
    {
        // private IDbContextFactory<BookContext> dbFactory;
        // public CRUD(IDbContextFactory<BookContext> dbFactory) => this.dbFactory = dbFactory;

        private BookContext db;
        public CRUD(BookContext db) => this.db = db;

        public void AddBook(Book book)
        {
            if (book.Author != null && book.Title != null && book.Description != null)
            {
                db.Add(book);
                db.SaveChanges();
            }
        }
        public Book? GetBook(Book book)
        {
            return db.Find(typeof(Book), book.ISBN) as Book;
        }
        public ICollection<Book> GetAllBooks()
        {
            return db.Books.ToList();
        }
        public void UpdateBook(Book book)
        {
            if (book.Author != null && book.Title != null && book.Description != null)
            {
                db.Update(book);
                db.SaveChanges();
            }
        }
        public void DeleteBook(Book book)
        {
            db.Remove(book);
            db.SaveChanges();
        }
    }
}