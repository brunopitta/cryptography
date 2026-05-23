namespace TradePosition.Application.DTOs;

public record PositionResponse(
    Guid Id,
    string Symbol,
    decimal NetQuantity,
    decimal AveragePrice,
    decimal RealizedPnL,
    string Side,
    DateTime LastUpdated
);
