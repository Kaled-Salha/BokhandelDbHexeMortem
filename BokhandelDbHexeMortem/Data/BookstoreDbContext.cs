using BokhandelDbHexeMortem.Models;
using Microsoft.EntityFrameworkCore;

namespace BokhandelDbHexeMortem.Data
{
    public class BookstoreDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BokhandelHexeDb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Publisher> Publishers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inventory>()
                .HasKey(i => new { i.StoreId, i.ISBN13 });

            modelBuilder.Entity<OrderItem>()
                .HasKey(i => new { i.OrderId, i.ISBN13 });

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Book)
                .WithMany()
                .HasForeignKey(i => i.ISBN13);
        }

    }
}
