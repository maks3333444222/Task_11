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
