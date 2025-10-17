using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        var employees = new List<Employee>
        {
            new Employee{Id=1, Name="Samith", Department="HR", Salary=50000, Age=28},
            new Employee{Id=2, Name="Suraj", Department="IT", Salary=110000, Age=35},
            new Employee{Id=3, Name="Akhil", Department="Finance", Salary=60000, Age=30},
            new Employee{Id=4, Name="Akhilesh", Department="IT", Salary=80000, Age=26},
            new Employee{Id=5, Name="Pavan", Department="HR", Salary=35000, Age=22},
            new Employee{Id=6, Name="Shivaji", Department="Finance", Salary=90000, Age=58}
        };

        Console.WriteLine("Total Employees: " + employees.Count());
        Console.WriteLine("Total Salary Payout: " + employees.Sum(e => e.Salary));
        Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));
        Console.WriteLine("Youngest Employee Age: " + employees.Min(e => e.Age));
        Console.WriteLine("Oldest Employee Age: " + employees.Max(e => e.Age));
        Console.WriteLine();

        var deptSummary = employees.GroupBy(e => e.Department)
                                   .Select(g => new
                                   {
                                       Dept = g.Key,
                                       Count = g.Count(),
                                       Avg = g.Average(e => e.Salary),
                                       Min = g.Min(e => e.Salary),
                                       Max = g.Max(e => e.Salary)
                                   });

        Console.WriteLine("Department-wise Summary:");
        foreach (var d in deptSummary)
        {
            Console.WriteLine($"{d.Dept} -> Count: {d.Count}, Avg: {d.Avg}, Min: {d.Min}, Max: {d.Max}");
        }
    }
}
