using Microsoft.AspNetCore.Mvc;
using TradePosition.Application.DTOs;
using TradePosition.Application.Interfaces;

namespace TradePosition.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TradesController(ITradePositionService service) : ControllerBase
{
    /// <summary>Registers a new trade and updates the corresponding position.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TradeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateTradeRequest request, CancellationToken ct)
    {
        var trade = await service.RegisterTradeAsync(request, ct);
        return CreatedAtAction(nameof(GetAll), new { symbol = trade.Symbol }, trade);
    }

    /// <summary>Returns trades, optionally filtered by symbol.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TradeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] string? symbol, CancellationToken ct)
    {
        var trades = await service.GetTradesAsync(symbol, ct);
        return Ok(trades);
    }
}
