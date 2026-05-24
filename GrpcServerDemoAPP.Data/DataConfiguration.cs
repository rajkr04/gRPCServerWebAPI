using GrpcServerDemoAPP.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrpcServerDemoAPP.Data
{
    public static class DataConfiguration
    {
        public static IServiceCollection UseDataConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            Console.WriteLine(configuration.GetConnectionString(nameof(testdbContext)));
            services.AddDbContext<testdbContext>(option => option.UseSqlServer(configuration.GetConnectionString(nameof(testdbContext))));
            services.AddScoped<IEmpRepository, EmpRepository>();
            return services;
        }
    }
}
