using ExamStarterApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExamStarterApi.Data
{
    public class OrderDbContext : DbContext
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerName = "John Doe",
                CustomerEmail = "john.doe@example.com",
                OrderDate = DateTime.SpecifyKind(DateTime.Parse("2026-01-01"), DateTimeKind.Utc),
                IsCompleted = true,
            },
            new Order
            {
                Id = 2,
                CustomerName = "Tohn Poe",
                CustomerEmail = "tohn.poe@example.com",
                OrderDate = DateTime.SpecifyKind(DateTime.Parse("2026-06-01"), DateTimeKind.Utc),
                IsCompleted = false,
            },
            new Order
            {
                Id = 3,
                CustomerName = "Bohn Toe",
                CustomerEmail = "bohn.toe@example.com",
                OrderDate = DateTime.SpecifyKind(DateTime.Parse("2026-03-01"), DateTimeKind.Utc),
                IsCompleted = true,
            }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem
                {
                    Id = 1,
                    ProductName = "Bread",
                    Quantity = 3,
                    UnitPrice = 1240.00m,
                    Description = "Description for Bread",
                    OrderId = 1
                },
                new OrderItem
                {
                    Id = 2,
                    ProductName = "Sour cream",
                    Quantity = 5,
                    UnitPrice = 750.00m,
                    Description = "Description for Sour cream",
                    OrderId = 2
                },
                new OrderItem
                {
                    Id = 3,
                    ProductName = "Cheese",
                    Quantity = 7,
                    UnitPrice = 3450.00m,
                    Description = "Description for Cheese",
                    OrderId = 3
                },
                new OrderItem
                {
                    Id = 4,
                    ProductName = "Butter",
                    Quantity = 3,
                    UnitPrice = 952.00m,
                    OrderId = 1
                },
                new OrderItem
                {
                    Id = 5,
                    ProductName = "Garbage bag",
                    Quantity = 9,
                    UnitPrice = 543.00m,
                    Description = "Description for Garbage bag",
                    OrderId = 2
                },
                new OrderItem
                {
                    Id = 6,
                    ProductName = "Salami",
                    Quantity = 4,
                    UnitPrice = 2640.00m,
                    OrderId = 3
                }
                );
        }
    }
}
