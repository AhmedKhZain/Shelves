
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shelves.Domain.Common;
using Shelves.Domain.Persistence;
using static Shelves.Domain.Reservation;

namespace Shelves.Services;

public class BackService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public BackService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckReservations(stoppingToken);

            await Task.Delay(
                TimeSpan.FromHours(1),
                stoppingToken
            );
        }
    }

    private async Task CheckReservations(
        CancellationToken stoppingToken)
    {
        int batchSize = 100;
        int pageNumber = 0;

        while (true)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ShelvesDbContext>();

            var reservations = await context.Reservations
                .Where(r => !r.IsReturned)
                .OrderBy(r => r.Id)
                .Skip(pageNumber * batchSize)
                .Take(batchSize)
                .ToListAsync(stoppingToken);

            if (reservations.Count == 0)
                break;

            var now = DateTime.UtcNow;

            foreach (var reservation in reservations)
            {
                if (now <= reservation.EndDate)
                {
                    reservation.CurrentReturnStatus = ReturnStatus.OnTime;
                    continue;
                }

                int lateDays = (now.Date - reservation.EndDate.Date).Days;

                reservation.CurrentReturnStatus = lateDays switch
                {
                    >= 1 and <= 3 => ReturnStatus.Late1To3Days,

                    >= 4 and <= 7 => ReturnStatus.Late4To7Days,

                    > 7 => ReturnStatus.VeryLate,

                    _ => ReturnStatus.OnTime
                };
            }

            await context.SaveChangesAsync(stoppingToken);

            pageNumber++;
        }
    }
}
