using TradePosition.Domain.Entities;

namespace TradePosition.Domain.Interfaces;

public interface ITradeRepository
{
    Task AddAsync(Trade trade, CancellationToken ct = default);
    Task<IReadOnlyList<Trade>> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task<IReadOnlyList<Trade>> GetAllAsync(CancellationToken ct = default);
}
