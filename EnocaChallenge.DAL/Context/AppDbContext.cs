using EnocaChallenge.BLL.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnocaChallenge.DAL.Context;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<Carrier> Carriers { get; set; } = null!;
  public DbSet<CarrierConfiguration> CarrierConfigurations { get; set; } = null!;
  public DbSet<Order> Orders { get; set; } = null!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    // Primary Key and Relationship Configurations
    modelBuilder.Entity<Carrier>()
        .HasKey(c => c.CarrierId);

    modelBuilder.Entity<CarrierConfiguration>()
        .HasKey(c => c.CarrierConfigurationId);

    modelBuilder.Entity<Order>()
        .HasKey(o => o.OrderId);

    // Carrier and CarrierConfiguration Relationship (One to Many)
    modelBuilder.Entity<Carrier>()
        .HasMany(c => c.CarrierConfigurations)
        .WithOne(cc => cc.Carrier)
        .HasForeignKey(cc => cc.CarrierId);

    // Carrier and Order Relationship (One to Many)
    modelBuilder.Entity<Carrier>()
        .HasMany(c => c.Orders)
        .WithOne(o => o.Carrier)
        .HasForeignKey(o => o.CarrierId);

    base.OnModelCreating(modelBuilder);
  }
}