using System;

namespace Practice11
{
    public class PublicBus : Transport
    {
        public int PassengerCapacity { get; }
        public int CurrentPassengers { get; private set; }

        public PublicBus(string id, double mileage, int passengerCapacity) : base(id, mileage)
        {
            if (passengerCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(passengerCapacity));
            PassengerCapacity = passengerCapacity;
            Speed = 40;
        }

        public void BoardPassengers(int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            if (count > PassengerCapacity - CurrentPassengers)
            {
                Console.WriteLine("Посадка отменена: превышена вместимость автобуса.");
                return;
            }
            CurrentPassengers += count;
            Console.WriteLine($"В автобусе {CurrentPassengers}/{PassengerCapacity} пассажиров.");
        }

        public override void Move(double distanceKm)
        {
            base.Move(distanceKm);
            Console.WriteLine("Автобус следует по городскому маршруту с остановками");
        }
    }
}
