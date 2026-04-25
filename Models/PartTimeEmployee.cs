namespace EmployeeManagementSystem.Models;

public class PartTimeEmployee : Employee
{
    public PartTimeEmployee(int id, string name, decimal salary)
        : base(id, name, salary)
    {
    }

    public override decimal CalculateBonus()
    {
        return Salary * 0.05m;
    }

    public override string GetEmployeeType()
    {
        return "Part-Time";
    }
}
