
using AdvertisingAgency.Data;
using AdvertisingAgency.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvertisingAgency.Services;

public class AdvertisingOrderBackgroundService
    : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<AdvertisingOrderBackgroundService>
        _logger;

    public AdvertisingOrderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AdvertisingOrderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Служба проверки рекламных заказов запущена.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var today = DateTime.Today;

                var completedCount = await context.AdvertisingOrders
                    .Where(o =>
                        o.Status == OrderStatus.Active &&
                        o.EndDate < today)
                    .ExecuteUpdateAsync(
                        setters => setters.SetProperty(
                            o => o.Status,
                            OrderStatus.Completed),
                        stoppingToken);

                if (completedCount > 0)
                {
                    _logger.LogInformation(
                        "Автоматически завершено заказов: {Count}",
                        completedCount);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Ошибка автоматического завершения заказов.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(30),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(
            "Служба проверки рекламных заказов остановлена.");
    }
}
