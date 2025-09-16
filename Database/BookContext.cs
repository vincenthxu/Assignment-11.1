using Microsoft.EntityFrameworkCore;
using Models;

namespace Database
{
    public class BookContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public BookContext(DbContextOptions options) : base(options)
        {
            Database.EnsureDeleted();
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            Random rng = new();
            modelBuilder.Entity<Book>().HasData(
                new Book() { ISBN = rng.NextInt64(1000000000000, 9999999999999), Author = "John Doe", Description = "An unpopular book", Title = "Unpopular Book" },
                new Book() { ISBN = rng.NextInt64(1000000000000, 9999999999999), Author = "Jane Doe", Description = "An unknown book", Title = "Unknown Book" }
            );
        }
    }
}
