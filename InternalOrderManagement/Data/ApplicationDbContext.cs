using InternalOrderManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace InternalOrderManagement.Data;

/// <summary>
/// EF Core DbContext: kapselt den Datenbankzugriff.
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    // Login ohne Rollen (einfach)
    public DbSet<AppUser> AppUsers => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.UserName)
            .IsUnique();
    }
}
