using Autos.Domain.Entities;
using Autos.Domain.Interfaces;
using Autos.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Autos.Infrastructure.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly AppDbContext _db;
        public CarRepository(AppDbContext db) => _db = db;

        public async Task AddAsync(Car car, CancellationToken ct = default)
        {
            await _db.Cars.AddAsync(car, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var e = await _db.Cars.FindAsync(new object[] { id }, ct);
            if (e == null) return;
            _db.Cars.Remove(e);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<Car?> GetByIdAsync(Guid id, CancellationToken ct = default)
            => await _db.Cars.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);

        public async Task<List<Car>> ListAsync(CancellationToken ct = default)
            => await _db.Cars.AsNoTracking().ToListAsync(ct);

        public async Task UpdateAsync(Car car, CancellationToken ct = default)
        {
            _db.Cars.Update(car);
            await _db.SaveChangesAsync(ct);
        }
    }
}
