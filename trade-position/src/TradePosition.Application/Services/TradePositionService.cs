using TradePosition.Application.DTOs;
using TradePosition.Application.Interfaces;
using TradePosition.Domain.Entities;
using TradePosition.Domain.Interfaces;

namespace TradePosition.Application.Services;

public class TradePositionService(ITradeRepository tradeRepo, IPositionRepository positionRepo) : ITradePositionService
{
    public async Task<TradeResponse> RegisterTradeAsync(CreateTradeRequest request, CancellationToken ct = default)
    {
        var trade = new Trade(request.Symbol, request.Direction, request.Quantity, request.Price, request.Timestamp);

        await tradeRepo.AddAsync(trade, ct);

        var position = await positionRepo.GetBySymbolAsync(trade.Symbol, ct);
        if (position is null)
        {
            position = new Position(trade.Symbol);
            position.ApplyTrade(trade);
            await positionRepo.AddAsync(position, ct);
        }
        else
        {
            position.ApplyTrade(trade);
            await positionRepo.UpdateAsync(position, ct);
        }

        return MapTrade(trade);
    }

    public async Task<IReadOnlyList<TradeResponse>> GetTradesAsync(string? symbol, CancellationToken ct = default)
    {
        var trades = symbol is null
            ? await tradeRepo.GetAllAsync(ct)
            : await tradeRepo.GetBySymbolAsync(symbol.ToUpperInvariant(), ct);

        return trades.Select(MapTrade).ToList();
    }

    public async Task<PositionResponse?> GetPositionAsync(string symbol, CancellationToken ct = default)
    {
        var position = await positionRepo.GetBySymbolAsync(symbol.ToUpperInvariant(), ct);
        return position is null ? null : MapPosition(position);
    }

    public async Task<IReadOnlyList<PositionResponse>> GetAllPositionsAsync(CancellationToken ct = default)
    {
        var positions = await positionRepo.GetAllAsync(ct);
        return positions.Select(MapPosition).ToList();
    }

    private static TradeResponse MapTrade(Trade t) =>
        new(t.Id, t.Symbol, t.Direction, t.Quantity, t.Price, t.Timestamp);

    private static PositionResponse MapPosition(Position p) =>
        new(p.Id, p.Symbol, p.NetQuantity, p.AveragePrice, p.RealizedPnL, GetSide(p.NetQuantity), p.LastUpdated);

    private static string GetSide(decimal netQty) => netQty switch
    {
        > 0 => "Long",
        < 0 => "Short",
        _ => "Flat"
    };
}
