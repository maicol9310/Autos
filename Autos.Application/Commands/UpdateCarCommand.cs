using Autos.Application.DTOs;
using Autos.Domain.Interfaces;
using MediatR;


namespace Autos.Application.Commands
{
    public record UpdateCarCommand(UpdateCarDto Car) : IRequest<CarDto?>;

    public class UpdateCarHandler : IRequestHandler<UpdateCarCommand, CarDto?>
    {
        private readonly ICarRepository _repo;
        public UpdateCarHandler(ICarRepository repo) => _repo = repo;

        public async Task<CarDto?> Handle(UpdateCarCommand request, CancellationToken cancellationToken)
        {
            var c = await _repo.GetByIdAsync(request.Car.Id, cancellationToken);
            if (c == null) return null;

            c.Update(request.Car.Make, request.Car.Model, request.Car.Year);
            await _repo.UpdateAsync(c, cancellationToken);
            return new CarDto(c.Id, c.Make, c.Model, c.Year);
        }
    }
}
