using Autos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Autos.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Car> Cars { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(eb =>
            {
                eb.HasKey(c => c.Id);
                eb.Property(c => c.Make).IsRequired().HasMaxLength(100);
                eb.Property(c => c.Model).IsRequired().HasMaxLength(100);
                eb.Property(c => c.Year).IsRequired();
            });
        }
    }
}
