using System;

class Program3
{
    static void Main()
    {
        Vehicle vehicle = new Vehicle();

        vehicle.Brand = "Toyota";
        vehicle.Model = "Fortuner";
        vehicle.Year = 2026;

        vehicle.DisplayDetails();
        vehicle.Start();
        vehicle.Stop();
    }
}