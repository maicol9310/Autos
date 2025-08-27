using Autos.Domain.Interfaces;
using MediatR;


namespace Autos.Application.Commands
{
    public record DeleteCarCommand(System.Guid Id) : IRequest;

    public class DeleteCarHandler : IRequestHandler<DeleteCarCommand>
    {
        private readonly ICarRepository _repo;
        public DeleteCarHandler(ICarRepository repo) => _repo = repo;

        public async Task<Unit> Handle(DeleteCarCommand request, CancellationToken cancellationToken)
        {
            await _repo.DeleteAsync(request.Id, cancellationToken);
            return Unit.Value;
        }
    }
}
