namespace EmployeeManagementSystem.Models;

public class FullTimeEmployee : Employee
{
    public FullTimeEmployee(int id, string name, decimal salary)
        : base(id, name, salary)
    {
    }

    public override decimal CalculateBonus()
    {
        return Salary * 0.20m;
    }

    public override string GetEmployeeType()
    {
        return "Full-Time";
    }
}
