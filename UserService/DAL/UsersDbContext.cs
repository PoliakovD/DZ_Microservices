using Microsoft.EntityFrameworkCore;
using Shared.Models;

namespace UserService.DAL;

public class UsersDbContext:DbContext
{
    public DbSet<User> Users { get; set; }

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
        modelBuilder.Entity<User>().ToTable("table_users");
        
        
        modelBuilder.Entity<User>()
            .HasIndex(o => o.Id)
            .IsUnique();
        
        modelBuilder.Entity<User>()
            .HasIndex(o => o.Email)
            .IsUnique();
        
        modelBuilder.Entity<User>()
            .Property(o => o.Email)
            .HasMaxLength(100);
        
     
    }
}
    
