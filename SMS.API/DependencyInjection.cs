using SMS.Application;
using SMS.Infrastructure;

namespace SMS.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services)
        {
            services.AddInfrastructureDI().AddApplicationDI();
            // Register core services here
            return services;
        }

    }
}
