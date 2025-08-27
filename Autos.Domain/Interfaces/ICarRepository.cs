using Autos.Domain.Entities;

namespace Autos.Domain.Interfaces
{
    public interface ICarRepository
    {
        Task<Car?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<List<Car>> ListAsync(CancellationToken ct = default);
        Task AddAsync(Car car, CancellationToken ct = default);
        Task UpdateAsync(Car car, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
