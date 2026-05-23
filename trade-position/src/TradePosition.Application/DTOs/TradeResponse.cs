using TradePosition.Domain.Enums;

namespace TradePosition.Application.DTOs;

public record TradeResponse(
    Guid Id,
    string Symbol,
    TradeDirection Direction,
    decimal Quantity,
    decimal Price,
    DateTime Timestamp
);
