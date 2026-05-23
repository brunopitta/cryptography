using Microsoft.EntityFrameworkCore;
using TradePosition.Domain.Entities;
using TradePosition.Domain.Interfaces;
using TradePosition.Infrastructure.Data;

namespace TradePosition.Infrastructure.Repositories;

public class TradeRepository(AppDbContext db) : ITradeRepository
{
    public async Task AddAsync(Trade trade, CancellationToken ct = default)
    {
        await db.Trades.AddAsync(trade, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Trade>> GetBySymbolAsync(string symbol, CancellationToken ct = default) =>
        await db.Trades
            .Where(t => t.Symbol == symbol)
            .OrderByDescending(t => t.Timestamp)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Trade>> GetAllAsync(CancellationToken ct = default) =>
        await db.Trades
            .OrderByDescending(t => t.Timestamp)
            .ToListAsync(ct);
}
