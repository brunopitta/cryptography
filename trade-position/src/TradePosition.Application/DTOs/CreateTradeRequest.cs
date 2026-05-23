using System.ComponentModel.DataAnnotations;
using TradePosition.Domain.Enums;

namespace TradePosition.Application.DTOs;

public record CreateTradeRequest(
    [Required, MinLength(1)] string Symbol,
    [Required] TradeDirection Direction,
    [Range(0.00000001, double.MaxValue, ErrorMessage = "Quantity must be positive.")] decimal Quantity,
    [Range(0.00000001, double.MaxValue, ErrorMessage = "Price must be positive.")] decimal Price,
    DateTime? Timestamp
);
