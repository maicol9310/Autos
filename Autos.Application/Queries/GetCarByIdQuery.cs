using Autos.Application.DTOs;
using Autos.Domain.Interfaces;
using MediatR;


namespace Autos.Application.Queries
{
    public record GetCarByIdQuery(System.Guid Id) : IRequest<CarDto?>;

    public class GetCarByIdHandler : IRequestHandler<GetCarByIdQuery, CarDto?>
    {
        private readonly ICarRepository _repo;
        public GetCarByIdHandler(ICarRepository repo) => _repo = repo;

        public async Task<CarDto?> Handle(GetCarByIdQuery request, CancellationToken cancellationToken)
        {
            var c = await _repo.GetByIdAsync(request.Id, cancellationToken);
            if (c == null) return null;
            return new CarDto(c.Id, c.Make, c.Model, c.Year);
        }
    }
}
