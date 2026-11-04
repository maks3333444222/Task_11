# Prakt-11 — Транспортный хаб

Практическая работа №11 «Наследование в C#».

Консольная программа обрабатывает автопарк из автобуса, двух электросамокатов и грузовика. Общие данные и методы вынесены в базовый класс Transport, а классы-наследники реализуют своё поведение. Программа показывает переопределение методов, sealed, проверку типа через is и приведение через as.

## Исходный код

### Program.cs

```csharp
using System;
using System.Globalization;
using System.Text;

namespace Practice11
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            Console.WriteLine("ПРАКТИЧЕСКАЯ №11 • ТРАНСПОРТНЫЙ ХАБ");
            Transport[] fleet = new Transport[4];
            fleet[0] = new PublicBus("BUS-01", 1000, 40);
            fleet[1] = new ElectricScooter("SCOOT-01", 50, 35);
            fleet[2] = new ElectricScooter("SCOOT-02", 80, 10);
            fleet[3] = new CargoTruck("TRUCK-01", 5000, 20, true);

            if (fleet[0] is PublicBus bus) bus.BoardPassengers(25);
            foreach (Transport item in fleet)
            {
                Console.WriteLine();
                item.Move(10.0); // CLR выбирает реализацию по настоящему типу объекта.
                if (item is ElectricScooter scooter && scooter.BatteryPercent < 20)
                    scooter.Recharge();

                CargoTruck? truck = item as CargoTruck;
                if (truck != null) truck.UnloadCargo();
            }

            Console.WriteLine("\nИтоговая сводка:");
            foreach (Transport item in fleet) item.DisplayInfo();
        }
    }
}
```

### Transport.cs

```csharp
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
```

### PublicBus.cs

```csharp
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
```

### ElectricScooter.cs

```csharp
using System;

namespace Practice11
{
    public sealed class ElectricScooter : Transport
    {
        private int _batteryPercent;
        public int BatteryPercent => _batteryPercent;

        public ElectricScooter(string id, double mileage, int batteryPercent) : base(id, mileage)
        {
            _batteryPercent = Math.Clamp(batteryPercent, 0, 100);
            Speed = 20;
        }

        public void Recharge()
        {
            _batteryPercent = 100;
            Console.WriteLine($"{Id}: аккумулятор заряжен до 100%.");
        }

        public override void Move(double distanceKm)
        {
            ValidateDistance(distanceKm);
            double required = Math.Ceiling(distanceKm * 2);
            if (required > _batteryPercent)
            {
                Console.WriteLine($"{Id}: движение заблокировано, заряд {_batteryPercent}%, нужно {required:F0}%.");
                return;
            }
            // Базовый метод сначала проверяет, что новый пробег допустим.
            base.Move(distanceKm);
            _batteryPercent -= (int)required;
            Console.WriteLine($"{Id}: осталось {_batteryPercent}% заряда.");
        }
    }

    // Попытка наследования (оставлена комментарием, чтобы проект собирался):
    // public class FastScooter : ElectricScooter { }
    // error CS0509: "FastScooter": не может быть производным от запечатанного типа "ElectricScooter".
}
```

### CargoTruck.cs

```csharp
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
```

## Скриншоты работы программы

### Скриншот 1

![Скриншот 1 — Prakt-11: код и результат выполнения](01.jpg)

### Скриншот 2

![Скриншот 2 — Prakt-11: вывод в консоли](02.jpg)
