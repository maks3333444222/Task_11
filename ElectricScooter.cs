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
