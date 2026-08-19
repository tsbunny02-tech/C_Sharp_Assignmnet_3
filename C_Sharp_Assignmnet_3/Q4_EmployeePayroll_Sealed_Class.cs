using System;

sealed class EmployeePayroll
{
    private double salary;

    public EmployeePayroll(double salary)
    {
        this.salary = salary;
    }

    public double CalculateTax()
    {
        return salary * 0.10;
    }

    public double CalculateNetSalary()
    {
        double tax = CalculateTax();
        return salary - tax;
    }

    public void DisplaySalary()
    {
        double tax = CalculateTax();
        double netSalary = CalculateNetSalary();

        Console.WriteLine("Salary: " + salary);
        Console.WriteLine("Tax: " + tax);
        Console.WriteLine("Net Salary: " + netSalary);
    }
}

class Program2
{
    static void Main()
    {
        EmployeePayroll employee = new EmployeePayroll(50000);

        employee.DisplaySalary();
    }
}