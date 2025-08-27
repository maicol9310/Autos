using Autos.Application.DTOs;
using Autos.Domain.Interfaces;
using MediatR;


namespace Autos.Application.Queries
{
    public record ListCarsQuery() : IRequest<List<CarDto>>;

    public class ListCarsHandler : IRequestHandler<ListCarsQuery, List<CarDto>>
    {
        private readonly ICarRepository _repo;
        public ListCarsHandler(ICarRepository repo) => _repo = repo;

        public async Task<List<CarDto>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var list = await _repo.ListAsync(cancellationToken);
            return list.Select(c => new CarDto(c.Id, c.Make, c.Model, c.Year)).ToList();
        }
    }
}
