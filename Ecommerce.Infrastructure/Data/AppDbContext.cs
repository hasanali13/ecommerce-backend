using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Name).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(200).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(20).HasDefaultValue("User");
        });

        // Product
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(2000);
            entity.Property(p => p.Price).HasColumnType("decimal(18,2)");
            entity.Property(p => p.OriginalPrice).HasColumnType("decimal(18,2)");
            entity.Property(p => p.ImageUrl).HasMaxLength(500);
            entity.Property(p => p.Badge).HasMaxLength(50);
            entity.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
        });

        // Category
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // Cart - one per user
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasOne(c => c.User).WithOne(u => u.Cart).HasForeignKey<Cart>(c => c.UserId);
        });

        // CartItem
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasOne(ci => ci.Cart).WithMany(c => c.Items).HasForeignKey(ci => ci.CartId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(ci => ci.Product).WithMany(p => p.CartItems).HasForeignKey(ci => ci.ProductId);
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(o => o.Status).HasMaxLength(50).HasDefaultValue("Pending");
            entity.Property(o => o.ShippingName).HasMaxLength(100);
            entity.Property(o => o.ShippingEmail).HasMaxLength(200);
            entity.Property(o => o.ShippingAddress).HasMaxLength(500);
            entity.Property(o => o.ShippingCity).HasMaxLength(100);
            entity.Property(o => o.ShippingZip).HasMaxLength(20);
            entity.HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserId);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(oi => oi.Price).HasColumnType("decimal(18,2)");
            entity.HasOne(oi => oi.Order).WithMany(o => o.Items).HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId);
        });

        // Review
        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(r => r.Comment).HasMaxLength(1000);
            entity.HasOne(r => r.User).WithMany(u => u.Reviews).HasForeignKey(r => r.UserId);
            entity.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId);
            entity.HasIndex(r => new { r.UserId, r.ProductId }).IsUnique();
        });

        // Seed categories matching the React frontend
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Footwear" },
            new Category { Id = 3, Name = "Clothing" },
            new Category { Id = 4, Name = "Accessories" },
            new Category { Id = 5, Name = "Bags" },
            new Category { Id = 6, Name = "Beauty" }
        );

        // Seed products matching the React frontend mock data
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1, Name = "Air Boost Sneakers", Description = "Experience ultimate comfort with our Air Boost technology. Perfect for everyday wear and athletic activities.",
                Price = 129.99m, OriginalPrice = 179.99m, Stock = 50, CategoryId = 2,
                ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=800&auto=format&fit=crop&q=60",
                Badge = "Sale", Rating = 4.8, ReviewCount = 128, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2, Name = "Luxe Minimalist Watch", Description = "Elegant timepiece with a clean, minimalist design. Swiss movement with sapphire crystal glass.",
                Price = 249.00m, Stock = 30, CategoryId = 4,
                ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&auto=format&fit=crop&q=60",
                Badge = "New", Rating = 4.9, ReviewCount = 89, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3, Name = "Urban Leather Backpack", Description = "Handcrafted leather backpack with modern functionality. Multiple compartments for organization.",
                Price = 189.00m, OriginalPrice = 220.00m, Stock = 25, CategoryId = 5,
                ImageUrl = "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=800&auto=format&fit=crop&q=60",
                Badge = "Sale", Rating = 4.7, ReviewCount = 64, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4, Name = "ProSound Wireless Headphones", Description = "Premium noise-cancelling headphones with 40-hour battery life. Hi-Res Audio certified.",
                Price = 299.00m, Stock = 40, CategoryId = 1,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&auto=format&fit=crop&q=60",
                Badge = "Bestseller", Rating = 4.9, ReviewCount = 256, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 5, Name = "Aviator Sunglasses", Description = "Classic aviator design with UV400 protection. Lightweight titanium frame.",
                Price = 89.00m, Stock = 60, CategoryId = 4,
                ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=800&auto=format&fit=crop&q=60",
                Rating = 4.6, ReviewCount = 42, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 6, Name = "Street Style Jacket", Description = "Contemporary street-style jacket with premium materials. Water-resistant and breathable.",
                Price = 159.00m, OriginalPrice = 199.00m, Stock = 35, CategoryId = 3,
                ImageUrl = "https://images.unsplash.com/photo-1551028719-00167b16eac5?w=800&auto=format&fit=crop&q=60",
                Badge = "Sale", Rating = 4.5, ReviewCount = 73, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 7, Name = "UltraSlim Smartphone", Description = "Flagship smartphone with edge-to-edge display. Powerful processor and pro-grade camera system.",
                Price = 899.00m, Stock = 20, CategoryId = 1,
                ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=800&auto=format&fit=crop&q=60",
                Badge = "New", Rating = 4.8, ReviewCount = 192, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 8, Name = "Noir Eau de Parfum", Description = "A captivating fragrance with notes of bergamot, black pepper, and sandalwood.",
                Price = 110.00m, Stock = 45, CategoryId = 6,
                ImageUrl = "https://images.unsplash.com/photo-1541643600914-78b084683601?w=800&auto=format&fit=crop&q=60",
                Badge = "Bestseller", Rating = 4.7, ReviewCount = 156, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Seed admin user (password: Admin@123)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Admin",
                Email = "admin@luxe.com",
                PasswordHash = "$2a$11$RRsWz0ToN4nkO1F8uiTcM.N519N4cQ5zpEQInOcXnpL09/VSvz0x2",
                Role = "Admin",
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 2,
                Name = "Demo User",
                Email = "demo@luxe.com",
                PasswordHash = "$2a$11$2DAZMGhO8viwMPSW4vp1J.EPnFrNnTwXRolIMOMGj34.HLBiZwZGW",
                Role = "User",
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
