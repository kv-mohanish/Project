namespace EmployeeManagementSystem.Models;

public class Employee
{
    public static string CompanyName = "ABC Technologies";

    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public Employee(int id, string name, decimal salary)
    {
        Id = id;
        Name = name;
        Salary = salary;
    }

    public virtual decimal CalculateBonus()
    {
        return 0;
    }

    public virtual string GetEmployeeType()
    {
        return "Employee";
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"{Id,-5} | {Name,-20} | {Salary,10:C} | {GetEmployeeType()}");
    }

    // Method overloading requirement.
    public void DisplayDetails(bool showCompanyName)
    {
        DisplayDetails();

        if (showCompanyName)
        {
            Console.WriteLine($"Company: {CompanyName}");
        }

    }
    
}
