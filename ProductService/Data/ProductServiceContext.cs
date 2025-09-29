using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    public class ProductServiceContext : DbContext
    {
        public ProductServiceContext(DbContextOptions<ProductServiceContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Gaming Laptop", Price = 999.99, Inventory = 10 },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless Mouse", Price = 29.99, Inventory = 50 },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical Keyboard", Price = 89.99, Inventory = 25 }
            );
        }
    }
}