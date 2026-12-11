using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp4
{
    abstract class Transport
    {
        private string name;
        private string manufacturer;
        private int year;

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым!");
                name = value.Trim();
            }
        }

        public string Manufacturer
        {
            get { return manufacturer; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Производитель не может быть пустым!");
                manufacturer = value.Trim();
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value < 1880 || value > DateTime.Now.Year)
                    throw new ArgumentException("Введите корректный год выпуска!");
                year = value;
            }
        }

        public Transport(string name, string manufacturer, int year)
        {
            Name = name;
            Manufacturer = manufacturer;
            Year = year;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Название: {Name}, Производитель: {Manufacturer}, Год выпуска: {Year}");
        }
    }

    class Plane : Transport
    {
        private int passengerCapacity;
        private int flightRange;

        public int PassengerCapacity
        {
            get { return passengerCapacity; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество пассажиров должно быть больше 0!");
                passengerCapacity = value;
            }
        }

        public int FlightRange
        {
            get { return flightRange; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Дальность полёта должна быть больше 0!");
                flightRange = value;
            }
        }

        public Plane(string name, string manufacturer, int year,int passengerCapacity, int flightRange): base(name, manufacturer, year)
        {
            PassengerCapacity = passengerCapacity;
            FlightRange = flightRange;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[САМОЛЁТ] {Name} | Производитель: {Manufacturer} | " +
                              $"Год выпуска: {Year} | Вместимость: {PassengerCapacity} пассажиров | " +
                              $"Дальность полёта: {FlightRange} км");
        }
    }

    class Train : Transport
    {
        private int wagonCount;
        private int maxSpeed;

        public int WagonCount
        {
            get { return wagonCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество вагонов должно быть больше 0!");
                wagonCount = value;
            }
        }

        public int MaxSpeed
        {
            get { return maxSpeed; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Скорость должна быть больше 0!");
                maxSpeed = value;
            }
        }

        public Train(string name, string manufacturer, int year,int wagonCount, int maxSpeed): base(name, manufacturer, year)
        {
            WagonCount = wagonCount;
            MaxSpeed = maxSpeed;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[ПОЕЗД] {Name} | Производитель: {Manufacturer} | " +
                              $"Год выпуска: {Year} | Количество вагонов: {WagonCount} | " +
                              $"Максимальная скорость: {MaxSpeed} км/ч");
        }
    }

    class Ship : Transport
    {
        private int crewCapacity;
        private int displacement;

        public int CrewCapacity
        {
            get { return crewCapacity; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Количество членов экипажа должно быть больше 0!");
                crewCapacity = value;
            }
        }

        public int Displacement
        {
            get { return displacement; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Водоизмещение должно быть больше 0!");
                displacement = value;
            }
        }

        public Ship(string name, string manufacturer, int year,int crewCapacity, int displacement): base(name, manufacturer, year)
        {
            CrewCapacity = crewCapacity;
            Displacement = displacement;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[КОРАБЛЬ] {Name} | Производитель: {Manufacturer} | " +
                              $"Год выпуска: {Year} | Вместимость экипажа: {CrewCapacity} человек | " +
                              $"Водоизмещение: {Displacement} тонн");
        }
    }

    class Program
    {
        static List<Transport> transports = new List<Transport>();

        static string ReadString(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Ошибка! Поле не может быть пустым.");

            } while (string.IsNullOrWhiteSpace(value));

            return value.Trim();
        }

        static int ReadInt(string message)
        {
            int number;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out number) && number > 0)
                    return number;

                Console.WriteLine("Ошибка! Введите положительное целое число.");
            }
        }

        static int ReadYear(string message)
        {
            int year;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out year) &&
                    year >= 1880 && year <= DateTime.Now.Year)
                    return year;

                Console.WriteLine("Ошибка! Введите корректный год выпуска.");
            }
        }

        static void AddTransport()
        {
            Console.WriteLine("\nВыберите тип транспорта:");
            Console.WriteLine("1. Самолёт");
            Console.WriteLine("2. Поезд");
            Console.WriteLine("3. Корабль");

            string type = ReadString("Ваш выбор: ");

            if (type != "1" && type != "2" && type != "3")
            {
                Console.WriteLine("Неверный тип транспорта!");
                return;
            }

            string name = ReadString("Название: ");
            string manufacturer = ReadString("Производитель: ");
            int year = ReadYear("Год выпуска: ");

            switch (type)
            {
                case "1":
                    int passengerCapacity = ReadInt("Количество пассажиров: ");
                    int flightRange = ReadInt("Дальность полёта (км): ");
                    transports.Add(new Plane(name, manufacturer, year,passengerCapacity, flightRange));
                    break;

                case "2":
                    int wagonCount = ReadInt("Количество вагонов: ");
                    int maxSpeed = ReadInt("Максимальная скорость (км/ч): ");
                    transports.Add(new Train(name, manufacturer, year,wagonCount, maxSpeed));
                    break;

                case "3":
                    int crewCapacity = ReadInt("Вместимость экипажа: ");
                    int displacement = ReadInt("Водоизмещение (тонн): ");
                    transports.Add(new Ship(name, manufacturer, year,crewCapacity, displacement));
                    break;
            }

            Console.WriteLine("Транспорт успешно добавлен!");
        }

        static void ShowTransports()
        {
            Console.WriteLine("\n===== СПИСОК ВСЕГО ТРАНСПОРТА =====");

            if (transports.Count == 0)
            {
                Console.WriteLine("Список транспорта пуст.");
                return;
            }

            foreach (Transport transport in transports)
            {
                transport.DisplayInfo();
            }

            Console.WriteLine($"Всего транспортных средств: {transports.Count}");
        }

        static void SearchTransport()
        {
            string search = ReadString("\nВведите название транспорта для поиска: ");

            List<Transport> result = transports
                .Where(t => t.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine("Транспортные средства не найдены.");
            }
            else
            {
                Console.WriteLine("\nРезультаты поиска:");
                foreach (Transport transport in result)
                {
                    transport.DisplayInfo();
                }
            }
        }

        static void FilterTransports()
        {
            Console.WriteLine("\nВыберите тип транспорта:");
            Console.WriteLine("1. Самолёты");
            Console.WriteLine("2. Поезда");
            Console.WriteLine("3. Корабли");

            string choice = ReadString("Выбор: ");

            List<Transport> result;

            switch (choice)
            {
                case "1":
                    result = transports.OfType<Plane>().Cast<Transport>().ToList();
                    break;

                case "2":
                    result = transports.OfType<Train>().Cast<Transport>().ToList();
                    break;

                case "3":
                    result = transports.OfType<Ship>().Cast<Transport>().ToList();
                    break;

                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }

            if (result.Count == 0)
            {
                Console.WriteLine("Транспорт данного типа не найден.");
                return;
            }

            Console.WriteLine("\nРезультат фильтрации:");
            foreach (Transport transport in result)
            {
                transport.DisplayInfo();
            }
        }

        static void Main()
        {
            transports.Add(new Plane("Boeing 737", "Boeing", 2018, 189, 5765));
            transports.Add(new Train("Сапсан", "Siemens", 2019, 10, 250));
            transports.Add(new Ship("Круизный лайнер", "Meyer Werft", 2020, 1500, 75000));

            while (true)
            {
                Console.WriteLine("\n========== МЕНЮ ==========");
                Console.WriteLine("1. Показать весь транспорт");
                Console.WriteLine("2. Добавить транспорт");
                Console.WriteLine("3. Найти транспорт по названию");
                Console.WriteLine("4. Фильтрация по типу транспорта");
                Console.WriteLine("5. Выход");
                Console.WriteLine("==========================");

                string choice = ReadString("Выберите действие: ");

                switch (choice)
                {
                    case "1":
                        ShowTransports();
                        break;

                    case "2":
                        AddTransport();
                        break;

                    case "3":
                        SearchTransport();
                        break;

                    case "4":
                        FilterTransports();
                        break;

                    case "5":
                        Console.WriteLine("Программа завершена.");
                        return;

                    default:
                        Console.WriteLine("Неверный пункт меню!");
                        break;
                }
            }
        }
    }
}
