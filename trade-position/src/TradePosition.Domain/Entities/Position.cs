using TradePosition.Domain.Enums;

namespace TradePosition.Domain.Entities;

/// <summary>
/// Tracks the net position for a symbol using weighted average cost.
/// NetQuantity > 0 = long, NetQuantity < 0 = short, 0 = flat.
/// </summary>
public class Position
{
    public Guid Id { get; private set; }
    public string Symbol { get; private set; }
    public decimal NetQuantity { get; private set; }
    public decimal AveragePrice { get; private set; }
    public decimal RealizedPnL { get; private set; }
    public DateTime LastUpdated { get; private set; }

    private Position() { Symbol = string.Empty; } // EF Core

    public Position(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Symbol cannot be empty.", nameof(symbol));

        Id = Guid.NewGuid();
        Symbol = symbol.ToUpperInvariant();
        NetQuantity = 0;
        AveragePrice = 0;
        RealizedPnL = 0;
        LastUpdated = DateTime.UtcNow;
    }

    public void ApplyTrade(Trade trade)
    {
        var tradeQty = trade.Direction == TradeDirection.Buy ? trade.Quantity : -trade.Quantity;
        var previousQty = NetQuantity;

        if (previousQty == 0)
        {
            // Flat position: open new position
            NetQuantity = tradeQty;
            AveragePrice = trade.Price;
        }
        else if (SameDirection(previousQty, tradeQty))
        {
            // Increasing existing position: update weighted average
            var totalQty = Math.Abs(previousQty) + Math.Abs(tradeQty);
            AveragePrice = (Math.Abs(previousQty) * AveragePrice + Math.Abs(tradeQty) * trade.Price) / totalQty;
            NetQuantity += tradeQty;
        }
        else
        {
            // Reducing or flipping position
            var closingQty = Math.Min(Math.Abs(previousQty), Math.Abs(tradeQty));

            // Realize P&L on the portion being closed
            if (previousQty > 0)
                RealizedPnL += (trade.Price - AveragePrice) * closingQty;
            else
                RealizedPnL += (AveragePrice - trade.Price) * closingQty;

            NetQuantity += tradeQty;

            if (NetQuantity == 0)
            {
                AveragePrice = 0;
            }
            else if (!SameDirection(previousQty, NetQuantity))
            {
                // Position flipped: new average is the trade price
                AveragePrice = trade.Price;
            }
            // else: partial close, average price stays
        }

        LastUpdated = DateTime.UtcNow;
    }

    public decimal UnrealizedPnL(decimal marketPrice)
    {
        if (NetQuantity == 0) return 0;
        return NetQuantity > 0
            ? (marketPrice - AveragePrice) * NetQuantity
            : (AveragePrice - marketPrice) * Math.Abs(NetQuantity);
    }

    private static bool SameDirection(decimal a, decimal b) => (a > 0 && b > 0) || (a < 0 && b < 0);
}
