using System;

namespace Autos.Application.DTOs
{
    public record CarDto(Guid Id, string Make, string Model, int Year);
    public record CreateCarDto(string Make, string Model, int Year);
    public record UpdateCarDto(Guid Id, string Make, string Model, int Year);
}