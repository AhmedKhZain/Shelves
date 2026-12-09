using Microsoft.Extensions.DependencyInjection;
using Shelves.Domain.Common;
using Shelves.Domain.Persistence;
using Shelves.Services.Auth.AuthServices;
using Shelves.Services.AuthrUseCases;
using Shelves.Services.BookUseCase;
using Shelves.Services.ClientuseCases;
using Shelves.Services.PaymentCases;
using Shelves.Services.ReservationUseCase;

namespace Shelves.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<IUnitOfWork, ShelvesDbContext>();
        NewMethod(services);
        return services;
    }

    private static void NewMethod(IServiceCollection services)
    {
        services.AddScoped<IAuthrService, AuthrService>();
    }
}
