using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection
        RegisterServices(
            this IServiceCollection services)
    {
        return services;
    }
}