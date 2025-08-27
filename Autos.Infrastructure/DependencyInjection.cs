using Autos.Domain.Interfaces;
using Autos.Infrastructure.Persistence;
using Autos.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Autos.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
        {
            var conn = cfg.GetConnectionString("DefaultConnection") ??
                "Server=Sys-50\\SQLEXPRESSJAN;Database=CarsDb;User Id=sa;Password=NTesla93*;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;";

            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(conn));

            services.AddScoped<ICarRepository, CarRepository>();

            return services;
        }
    }
}
