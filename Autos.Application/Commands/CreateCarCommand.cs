using Autos.Application.DTOs;
using Autos.Domain.Entities;
using Autos.Domain.Interfaces;
using MediatR;


namespace Autos.Application.Commands
{
    public record CreateCarCommand(CreateCarDto Car) : IRequest<CarDto>;

    public class CreateCarHandler : IRequestHandler<CreateCarCommand, CarDto>
    {
        private readonly ICarRepository _repo;
        public CreateCarHandler(ICarRepository repo) => _repo = repo;

        public async Task<CarDto> Handle(CreateCarCommand request, CancellationToken cancellationToken)
        {
            var dto = request.Car;
            var entity = new Car(dto.Make, dto.Model, dto.Year);
            await _repo.AddAsync(entity, cancellationToken);
            return new CarDto(entity.Id, entity.Make, entity.Model, entity.Year);
        }
    }
}
