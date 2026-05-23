using TradePosition.Domain.Entities;

namespace TradePosition.Domain.Interfaces;

public interface IPositionRepository
{
    Task<Position?> GetBySymbolAsync(string symbol, CancellationToken ct = default);
    Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Position position, CancellationToken ct = default);
    Task UpdateAsync(Position position, CancellationToken ct = default);
}
