using Microsoft.EntityFrameworkCore;
using OnlineStoreAPI.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CartItem>()
            .Property(c => c.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.Total)
            .HasPrecision(18, 2);

        // Seed initial products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 899.99m, Description = "High-performance laptop", Stock = 10 },
            new Product { Id = 2, Name = "Mouse", Price = 29.99m, Description = "Wireless mouse", Stock = 50 },
            new Product { Id = 3, Name = "Keyboard", Price = 79.99m, Description = "Mechanical keyboard", Stock = 30 },
            new Product { Id = 4, Name = "Monitor", Price = 299.99m, Description = "4K monitor", Stock = 15 },
            new Product { Id = 5, Name = "Headphones", Price = 149.99m, Description = "Noise-cancelling headphones", Stock = 25 }
        );
    }
}
   
