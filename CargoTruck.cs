using System;

namespace Practice11
{
    public class CargoTruck : Transport
    {
        public double MaxCargoTons { get; }
        public bool HasTrailer { get; set; }

        public CargoTruck(string id, double mileage, double maxCargoTons, bool hasTrailer)
            : base(id, mileage)
        {
            if (!double.IsFinite(maxCargoTons) || maxCargoTons <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxCargoTons));
            MaxCargoTons = maxCargoTons;
            HasTrailer = hasTrailer;
            Speed = 60;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Грузоподъёмность: {MaxCargoTons:F1} т; прицеп: {HasTrailer}.");
        }

        public void UnloadCargo()
        {
            Console.WriteLine($"{Id}: выполнена выгрузка кузова.");
        }
    }
}
