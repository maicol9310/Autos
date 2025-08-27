using System;

namespace Autos.Domain.Entities
{
    public class Car
    {
        public Guid Id { get; private set; }
        public string Make { get; private set; } = null!;
        public string Model { get; private set; } = null!;
        public int Year { get; private set; }

        protected Car() { } // para EF Core

        public Car(string make, string model, int year)
        {
            Id = Guid.NewGuid();
            Update(make, model, year);
        }

        public void Update(string make, string model, int year)
        {
            if (string.IsNullOrWhiteSpace(make)) throw new ArgumentException("Make required", nameof(make));
            if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model required", nameof(model));
            if (year < 1886) throw new ArgumentException("Year invalid", nameof(year)); // primer auto ~1886

            Make = make;
            Model = model;
            Year = year;
        }
    }
}
