using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.DAL;

public class OrdersDbContext:DbContext
{
    public DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
        
        optionsBuilder
            .UseNpgsql(config.GetConnectionString("Postgresql"))
            .LogTo(Console.WriteLine, LogLevel.Information);
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().ToTable("table_orders");
        
        
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.Id)
            .IsUnique();
        
    }
}
    
