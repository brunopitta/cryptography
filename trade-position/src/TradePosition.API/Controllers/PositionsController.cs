using Microsoft.AspNetCore.Mvc;
using TradePosition.Application.DTOs;
using TradePosition.Application.Interfaces;

namespace TradePosition.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PositionsController(ITradePositionService service) : ControllerBase
{
    /// <summary>Returns all positions.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PositionResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var positions = await service.GetAllPositionsAsync(ct);
        return Ok(positions);
    }

    /// <summary>Returns the position for a specific symbol.</summary>
    [HttpGet("{symbol}")]
    [ProducesResponseType(typeof(PositionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySymbol(string symbol, CancellationToken ct)
    {
        var position = await service.GetPositionAsync(symbol, ct);
        return position is null ? NotFound() : Ok(position);
    }
}
