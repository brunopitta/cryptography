using TradePosition.Application.DTOs;

namespace TradePosition.Application.Interfaces;

public interface ITradePositionService
{
    Task<TradeResponse> RegisterTradeAsync(CreateTradeRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<TradeResponse>> GetTradesAsync(string? symbol, CancellationToken ct = default);
    Task<PositionResponse?> GetPositionAsync(string symbol, CancellationToken ct = default);
    Task<IReadOnlyList<PositionResponse>> GetAllPositionsAsync(CancellationToken ct = default);
}
