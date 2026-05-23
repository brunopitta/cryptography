using FluentAssertions;
using TradePosition.Domain.Entities;
using TradePosition.Domain.Enums;

namespace TradePosition.UnitTests.Services;

public class PositionCalculationTests
{
    [Fact]
    public void ApplyTrade_Buy_OpensLongPosition()
    {
        var position = new Position("BTC");
        var trade = new Trade("BTC", TradeDirection.Buy, 1m, 50_000m);

        position.ApplyTrade(trade);

        position.NetQuantity.Should().Be(1m);
        position.AveragePrice.Should().Be(50_000m);
        position.RealizedPnL.Should().Be(0m);
    }

    [Fact]
    public void ApplyTrade_Sell_OpensShortPosition()
    {
        var position = new Position("ETH");
        var trade = new Trade("ETH", TradeDirection.Sell, 2m, 3_000m);

        position.ApplyTrade(trade);

        position.NetQuantity.Should().Be(-2m);
        position.AveragePrice.Should().Be(3_000m);
        position.RealizedPnL.Should().Be(0m);
    }

    [Fact]
    public void ApplyTrade_TwoBuys_UpdatesWeightedAveragePrice()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 1m, 40_000m));
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 1m, 60_000m));

        position.NetQuantity.Should().Be(2m);
        position.AveragePrice.Should().Be(50_000m);
        position.RealizedPnL.Should().Be(0m);
    }

    [Fact]
    public void ApplyTrade_PartialSell_RealizesCorrectPnL()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 2m, 40_000m));
        position.ApplyTrade(new Trade("BTC", TradeDirection.Sell, 1m, 50_000m));

        position.NetQuantity.Should().Be(1m);
        position.AveragePrice.Should().Be(40_000m);
        position.RealizedPnL.Should().Be(10_000m); // (50k - 40k) * 1
    }

    [Fact]
    public void ApplyTrade_FullClose_FlatPosition()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 1m, 40_000m));
        position.ApplyTrade(new Trade("BTC", TradeDirection.Sell, 1m, 45_000m));

        position.NetQuantity.Should().Be(0m);
        position.AveragePrice.Should().Be(0m);
        position.RealizedPnL.Should().Be(5_000m);
    }

    [Fact]
    public void ApplyTrade_FlipLongToShort_RealizesLongPnLAndOpensShort()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 1m, 40_000m));
        // Sell 2: closes 1 long (PnL realized), opens 1 short at 50k
        position.ApplyTrade(new Trade("BTC", TradeDirection.Sell, 2m, 50_000m));

        position.NetQuantity.Should().Be(-1m);
        position.AveragePrice.Should().Be(50_000m);
        position.RealizedPnL.Should().Be(10_000m); // (50k - 40k) * 1
    }

    [Fact]
    public void ApplyTrade_ShortPartialClose_RealizesCorrectPnL()
    {
        var position = new Position("ETH");
        position.ApplyTrade(new Trade("ETH", TradeDirection.Sell, 3m, 3_000m));
        position.ApplyTrade(new Trade("ETH", TradeDirection.Buy, 1m, 2_500m));

        position.NetQuantity.Should().Be(-2m);
        position.AveragePrice.Should().Be(3_000m);
        position.RealizedPnL.Should().Be(500m); // (3k - 2.5k) * 1
    }

    [Fact]
    public void UnrealizedPnL_LongPosition_ReturnsCorrectValue()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 2m, 40_000m));

        position.UnrealizedPnL(45_000m).Should().Be(10_000m); // (45k - 40k) * 2
    }

    [Fact]
    public void UnrealizedPnL_ShortPosition_ReturnsCorrectValue()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Sell, 2m, 50_000m));

        position.UnrealizedPnL(45_000m).Should().Be(10_000m); // (50k - 45k) * 2
    }

    [Fact]
    public void Trade_InvalidQuantity_ThrowsArgumentException()
    {
        var act = () => new Trade("BTC", TradeDirection.Buy, 0m, 40_000m);
        act.Should().Throw<ArgumentException>().WithMessage("*Quantity*");
    }

    [Fact]
    public void Trade_EmptySymbol_ThrowsArgumentException()
    {
        var act = () => new Trade("", TradeDirection.Buy, 1m, 40_000m);
        act.Should().Throw<ArgumentException>().WithMessage("*Symbol*");
    }
}
