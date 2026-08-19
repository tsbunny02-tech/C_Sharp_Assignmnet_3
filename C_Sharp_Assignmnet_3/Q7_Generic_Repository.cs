using System;
using System.Collections.Generic;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return Id + " - " + Name;
    }
}

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return Id + " - " + Name;
    }
}

class Repository<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public void Display()
    {
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }
}

class Program5
{
    static void Main()
    {
        Repository<Student> studentRepository =
            new Repository<Student>();

        studentRepository.Add(new Student(1, "Rahul"));
        studentRepository.Add(new Student(2, "Aman"));

        Console.WriteLine("Students:");
        studentRepository.Display();

        Repository<Employee> employeeRepository =
            new Repository<Employee>();

        employeeRepository.Add(new Employee(101, "Raj"));
        employeeRepository.Add(new Employee(102, "Vikas"));

        Console.WriteLine("\nEmployees:");
        employeeRepository.Display();
    }
}