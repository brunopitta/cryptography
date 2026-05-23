using Microsoft.EntityFrameworkCore;
using TradePosition.Domain.Entities;
using TradePosition.Domain.Interfaces;
using TradePosition.Infrastructure.Data;

namespace TradePosition.Infrastructure.Repositories;

public class PositionRepository(AppDbContext db) : IPositionRepository
{
    public async Task<Position?> GetBySymbolAsync(string symbol, CancellationToken ct = default) =>
        await db.Positions.FirstOrDefaultAsync(p => p.Symbol == symbol, ct);

    public async Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct = default) =>
        await db.Positions.OrderBy(p => p.Symbol).ToListAsync(ct);

    public async Task AddAsync(Position position, CancellationToken ct = default)
    {
        await db.Positions.AddAsync(position, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Position position, CancellationToken ct = default)
    {
        db.Positions.Update(position);
        await db.SaveChangesAsync(ct);
    }
}
