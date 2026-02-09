using Microsoft.EntityFrameworkCore;
using OrdersAPI.Models;

namespace OrdersAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed 50 sample orders with varied data for testing pagination and filtering
        var orders = new List<Order>();
        var random = new Random(42); // Fixed seed for reproducibility
        var statuses = new[] { "Pending", "Processing", "Completed", "Cancelled" };
        var customerNames = new[]
        {
            "John Doe", "Jane Smith", "Bob Johnson", "Alice Brown", "Charlie Wilson",
            "Emma Davis", "Michael Miller", "Olivia Garcia", "William Martinez", "Sophia Rodriguez",
            "James Anderson", "Isabella Taylor", "Benjamin Thomas", "Mia Hernandez", "Lucas Moore",
            "Ava Martin", "Henry Jackson", "Charlotte Thompson", "Alexander White", "Amelia Lopez",
            "Daniel Lee", "Harper Gonzalez", "Matthew Harris", "Evelyn Clark", "Jackson Lewis",
            "Abigail Robinson", "Sebastian Walker", "Emily Hall", "Aiden Allen", "Elizabeth Young",
            "Joseph King", "Sofia Wright", "David Scott", "Avery Green", "Samuel Adams",
            "Ella Baker", "Owen Nelson", "Scarlett Carter", "Luke Mitchell", "Grace Perez",
            "Jack Roberts", "Chloe Turner", "Ryan Phillips", "Lily Campbell", "Nathan Parker",
            "Zoey Evans", "Isaac Edwards", "Hannah Collins", "Caleb Stewart", "Aria Morris"
        };

        for (int i = 1; i <= 50; i++)
        {
            // Generate varied order dates across the past 60 days
            var daysAgo = random.Next(0, 60);
            var orderDate = DateTime.UtcNow.AddDays(-daysAgo).Date;
            
            // Generate varied amounts between $10 and $1000
            var amount = Math.Round((decimal)(random.NextDouble() * 990 + 10), 2);
            
            // Select status with weighted distribution
            var statusIndex = random.Next(100);
            var status = statusIndex switch
            {
                < 30 => "Completed",    // 30% completed
                < 55 => "Processing",   // 25% processing
                < 80 => "Pending",      // 25% pending
                _ => "Cancelled"        // 20% cancelled
            };

            orders.Add(new Order
            {
                Id = i,
                CustomerName = customerNames[i - 1],
                Amount = amount,
                Status = status,
                OrderDate = orderDate,
                CreatedAt = orderDate.AddHours(random.Next(8, 18))
            });
        }

        modelBuilder.Entity<Order>().HasData(orders);
    }
}
