using System;

namespace RideHailingApp
{
    // Driver class
    class Driver
    {
        public string Name;
        public string MotoPlateNumber;
        public bool IsAvailable;

        public Driver(string name, string plate, bool available)
        {
            Name = name;
            MotoPlateNumber = plate;
            IsAvailable = available;
        }

        public override string ToString()
        {
            return Name + " | Plate: " + MotoPlateNumber + " | Available: " + IsAvailable;
        }
    }

    // Passenger class
    class Passenger
    {
        public string Name;

        public Passenger(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    // RideService class
    class RideService
    {
        public List<Driver> Drivers = new List<Driver>();
        public List<Passenger> Passengers = new List<Passenger>();
    }

    // Main program
    class Program
    {
        static void Main(string[] args)
        {
            RideService rideService = new RideService();

            while (true)
            {
                Console.WriteLine("\n--- Ride Hailing System ---");
                Console.WriteLine("1. Register Driver");
                Console.WriteLine("2. Register Passenger");
                Console.WriteLine("3. View Drivers");
                Console.WriteLine("4. View Passengers");
                Console.Write("Choose option (1-4): ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    // Register driver
                    Console.Write("Driver Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Moto Plate Number: ");
                    string plate = Console.ReadLine();

                    Console.Write("Is the driver available? (yes/no): ");
                    string availableInput = Console.ReadLine().ToLower();
                    bool available = (availableInput == "yes" || availableInput == "y");

                    Driver driver = new Driver(name, plate, available);
                    rideService.Drivers.Add(driver);

                    Console.WriteLine("Driver registered!");
                }
                else if (choice == "2")
                {
                    // Register passenger
                    Console.Write("Passenger Name: ");
                    string name = Console.ReadLine();

                    Passenger passenger = new Passenger(name);
                    rideService.Passengers.Add(passenger);

                    Console.WriteLine("Passenger registered!");
                }
                else if (choice == "3")
                {
                    // Show all drivers
                    Console.WriteLine("\n--- Drivers ---");
                    if (rideService.Drivers.Count == 0)
                        Console.WriteLine("No drivers yet.");
                    else
                        foreach (Driver d in rideService.Drivers)
                            Console.WriteLine(d);
                }
                else if (choice == "4")
                {
                    // Show all passengers
                    Console.WriteLine("\n--- Passengers ---");
                    if (rideService.Passengers.Count == 0)
                        Console.WriteLine("No passengers yet.");
                    else
                        foreach (Passenger p in rideService.Passengers)
                            Console.WriteLine(p);
                }
                else
                {
                    Console.WriteLine("Invalid choice, please enter 1-4.");
                }
            }
        }
    }
}
