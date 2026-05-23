using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TradePosition.Application.Interfaces;
using TradePosition.Application.Services;
using TradePosition.Domain.Interfaces;
using TradePosition.Infrastructure.Data;
using TradePosition.Infrastructure.Repositories;

namespace TradePosition.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("TradePositionDb"));

        services.AddScoped<ITradeRepository, TradeRepository>();
        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<ITradePositionService, TradePositionService>();

        return services;
    }
}
