using Peerstack.Application;
using Peerstack.Persistence;
using Peerstack.Infrastructure;

namespace Peerstack.API.Configurations
{
    public static class ServiceRegistrationsConfiguration
    {
        public static IServiceCollection AddLayeredServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddApplication();
            services.AddPersistence(configuration);
            services.AddInfrastructure(configuration);

            return services;
        }
    }

}
