using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TestApp.Application.Orders;
using TestApp.Application.Auth;
using TestApp.Application.Users;

namespace TestApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Register one line per service. For many entities, this can be swapped
        // for assembly scanning (e.g. Scrutor) if the list gets long.
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
