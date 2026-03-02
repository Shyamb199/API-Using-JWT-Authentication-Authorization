using EmployeeMarkEntry.Repository.Factory;
using EmployeeMarkEntry.Repository.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeMarkEntry.Repository.Container
{
    public static class CustomContainer
    {
        public static void AddCustomContainerUM(this IServiceCollection services, IConfiguration configuration)
        {
            IUMConnectionFactory UMconnectionFactory = new UMConnectionFactory(configuration.GetConnectionString("DefaultConnection")!);
            services.AddSingleton<IUMConnectionFactory>(UMconnectionFactory);

            //Write code here
            services.AddSingleton<IEmployeeMarkEntryRepository, EmployeeMarkEntryRepository>();
            services.AddScoped<TokenService>();
        }
    }
}
