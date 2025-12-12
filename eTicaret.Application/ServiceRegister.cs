
namespace eTicaret.Application;

public static class ServiceRegister
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfr =>
        {

            cfr.RegisterServicesFromAssembly(typeof(ServiceRegister).Assembly);
        });
        return services;

    }
}
