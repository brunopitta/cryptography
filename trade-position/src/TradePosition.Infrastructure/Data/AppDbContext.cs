using Microsoft.EntityFrameworkCore;
using TradePosition.Domain.Entities;

namespace TradePosition.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<Position> Positions => Set<Position>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trade>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Symbol).IsRequired().HasMaxLength(20);
            e.Property(t => t.Quantity).HasPrecision(18, 8);
            e.Property(t => t.Price).HasPrecision(18, 8);
            e.HasIndex(t => t.Symbol);
        });

        modelBuilder.Entity<Position>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Symbol).IsRequired().HasMaxLength(20);
            e.Property(p => p.NetQuantity).HasPrecision(18, 8);
            e.Property(p => p.AveragePrice).HasPrecision(18, 8);
            e.Property(p => p.RealizedPnL).HasPrecision(18, 8);
            e.HasIndex(p => p.Symbol).IsUnique();
        });
    }
}
