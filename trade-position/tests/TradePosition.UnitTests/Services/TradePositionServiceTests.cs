using FluentAssertions;
using NSubstitute;
using TradePosition.Application.DTOs;
using TradePosition.Application.Services;
using TradePosition.Domain.Entities;
using TradePosition.Domain.Enums;
using TradePosition.Domain.Interfaces;

namespace TradePosition.UnitTests.Services;

public class TradePositionServiceTests
{
    private readonly ITradeRepository _tradeRepo = Substitute.For<ITradeRepository>();
    private readonly IPositionRepository _positionRepo = Substitute.For<IPositionRepository>();
    private readonly TradePositionService _sut;

    public TradePositionServiceTests()
    {
        _sut = new TradePositionService(_tradeRepo, _positionRepo);
    }

    [Fact]
    public async Task RegisterTradeAsync_NewSymbol_CreatesPositionAndReturnsTradeResponse()
    {
        var request = new CreateTradeRequest("BTC", TradeDirection.Buy, 1m, 50_000m, null);
        _positionRepo.GetBySymbolAsync("BTC").Returns((Position?)null);

        var result = await _sut.RegisterTradeAsync(request);

        result.Symbol.Should().Be("BTC");
        result.Direction.Should().Be(TradeDirection.Buy);
        result.Quantity.Should().Be(1m);
        result.Price.Should().Be(50_000m);

        await _tradeRepo.Received(1).AddAsync(Arg.Any<Trade>());
        await _positionRepo.Received(1).AddAsync(Arg.Any<Position>());
        await _positionRepo.DidNotReceive().UpdateAsync(Arg.Any<Position>());
    }

    [Fact]
    public async Task RegisterTradeAsync_ExistingSymbol_UpdatesPosition()
    {
        var existingPosition = new Position("ETH");
        existingPosition.ApplyTrade(new Trade("ETH", TradeDirection.Buy, 1m, 3_000m));

        var request = new CreateTradeRequest("ETH", TradeDirection.Buy, 1m, 4_000m, null);
        _positionRepo.GetBySymbolAsync("ETH").Returns(existingPosition);

        await _sut.RegisterTradeAsync(request);

        await _positionRepo.Received(1).UpdateAsync(existingPosition);
        await _positionRepo.DidNotReceive().AddAsync(Arg.Any<Position>());
    }

    [Fact]
    public async Task GetPositionAsync_UnknownSymbol_ReturnsNull()
    {
        _positionRepo.GetBySymbolAsync("UNKNOWN").Returns((Position?)null);

        var result = await _sut.GetPositionAsync("UNKNOWN");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPositionAsync_KnownSymbol_ReturnsMappedResponse()
    {
        var position = new Position("BTC");
        position.ApplyTrade(new Trade("BTC", TradeDirection.Buy, 2m, 40_000m));
        _positionRepo.GetBySymbolAsync("BTC").Returns(position);

        var result = await _sut.GetPositionAsync("BTC");

        result.Should().NotBeNull();
        result!.Symbol.Should().Be("BTC");
        result.NetQuantity.Should().Be(2m);
        result.Side.Should().Be("Long");
    }
}
