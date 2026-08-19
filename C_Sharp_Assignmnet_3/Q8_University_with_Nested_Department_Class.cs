using System;

class University
{
    public string UniversityName { get; set; }

    public class Department
    {
        public string DepartmentName { get; set; }
        public string HODName { get; set; }
        public int FacultyMembers { get; set; }

        public void DisplayDepartment()
        {
            Console.WriteLine("Department: " + DepartmentName);
            Console.WriteLine("HOD: " + HODName);
            Console.WriteLine("Faculty Members: " + FacultyMembers);
        }
    }
}

class Program6
{
    static void Main()
    {
        University university = new University();

        university.UniversityName = "GLA University";

        University.Department department =
            new University.Department();

        department.DepartmentName = "Computer Applications";
        department.HODName = "Dr. Sharma";
        department.FacultyMembers = 25;

        Console.WriteLine("University: " +
                          university.UniversityName);

        department.DisplayDepartment();
    }
}