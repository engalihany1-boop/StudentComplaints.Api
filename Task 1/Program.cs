using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

internal class Program
{
    private static void Main(string[] args)
    {
        Employee p1 = new Employee();
        p1.name = "ALI";
        p1.age = 19;
        p1.salary = 2000;

        Employee p2 = new Employee();
        p2.name="AHMED";
        p2.age = 20;
        p2.salary = 2500;

                Employee.DisplayEmployeeInfo(p1);
       Employee.DisplayEmployeeInfo(p2);
        Employee.checkSalary(p1, p2);
    }
}
class Employee
{
    public string name;
    public int age;
    public int salary;

    public static void DisplayEmployeeInfo(Employee p)
    {
        Console.WriteLine("The Employee name is: " + p.name + " " + "The Employee age is: " +p.age +" " +" The Employee salary is: " + p.salary); 
    }
    public static void checkSalary(Employee p1, Employee p2)
    {
        if (p1.salary==p2.salary)
        {
            Console.WriteLine("They have the same salary");
        }
        else
        {
            Console.WriteLine("They have different salary");
        }
    }
}