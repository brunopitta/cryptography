using TradePosition.Domain.Enums;

namespace TradePosition.Domain.Entities;

public class Trade
{
    public Guid Id { get; private set; }
    public string Symbol { get; private set; }
    public TradeDirection Direction { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal Price { get; private set; }
    public DateTime Timestamp { get; private set; }

    private Trade() { Symbol = string.Empty; } // EF Core

    public Trade(string symbol, TradeDirection direction, decimal quantity, decimal price, DateTime? timestamp = null)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol cannot be empty.", nameof(symbol));
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));
        if (price <= 0)
            throw new ArgumentException("Price must be positive.", nameof(price));

        Id = Guid.NewGuid();
        Symbol = symbol.ToUpperInvariant();
        Direction = direction;
        Quantity = quantity;
        Price = price;
        Timestamp = timestamp ?? DateTime.UtcNow;
    }
}
