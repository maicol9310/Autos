using Autos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure
{
    // Permite generar migraciones desde el proyecto Infrastructure (dotnet ef)
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=Sys-50\\SQLEXPRESSJAN;Database=CarsDb;User Id=sa;Password=NTesla93*;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=False;");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
