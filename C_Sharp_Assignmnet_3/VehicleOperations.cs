using System;

public partial class Vehicle
{
    public void Start()
    {
        Console.WriteLine(Brand + " " + Model + " is starting.");
    }

    public void Stop()
    {
        Console.WriteLine(Brand + " " + Model + " is stopping.");
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Model: " + Model);
        Console.WriteLine("Year: " + Year);
    }
}