using System;

public record Student(
    int RollNumber,
    string Name,
    string Course,
    int Semester
);

class Program4
{
    static void Main()
    {
        Student student1 = new Student(
            101,
            "Rahul",
            "MCA",
            2
        );

        Student student2 = new Student(
            101,
            "Rahul",
            "MCA",
            2
        );

        Console.WriteLine("Student 1:");
        Console.WriteLine(student1);

        Console.WriteLine("\nStudent 2:");
        Console.WriteLine(student2);

        Console.WriteLine("\nAre both students equal?");
        Console.WriteLine(student1 == student2);
    }
}