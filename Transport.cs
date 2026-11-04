using System;

namespace Practice11
{
    public class Transport
    {
        protected string TransportId;
        protected int CurrentSpeed;
        private double _mileageKm;

        public string Id => TransportId;
        public double Mileage => _mileageKm;
        public int Speed
        {
            get => CurrentSpeed;
            protected set => CurrentSpeed = Math.Max(0, value);
        }

        public Transport(string id, double mileage)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Нужен ID.", nameof(id));
            ValidateDistance(mileage);
            TransportId = id;
            _mileageKm = mileage;
        }

        protected static void ValidateDistance(double distanceKm)
        {
            if (!double.IsFinite(distanceKm) || distanceKm < 0)
                throw new ArgumentOutOfRangeException(nameof(distanceKm), "Дистанция должна быть конечной и >= 0.");
        }

        public virtual void Move(double distanceKm)
        {
            ValidateDistance(distanceKm);
            if (!double.IsFinite(_mileageKm + distanceKm)) throw new OverflowException();
            _mileageKm += distanceKm;
            Console.WriteLine($"{Id}: пройдено {distanceKm:F1} км, общий пробег {Mileage:F1} км.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID={Id}, скорость={Speed} км/ч, пробег={Mileage:F1} км.");
        }
    }
}
