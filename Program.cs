using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem;

public class Program
{
    public static void Main()
    {
        AuthService authService = new AuthService();

        if (!authService.Login())
        {
            return;
        }

        EmployeeService employeeService = new EmployeeService();
        bool isRunning = true;

        do
        {
            ShowMenu();
            int choice = ReadMenuChoice();
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    employeeService.AddEmployee();
                    break;
                case 2:
                    employeeService.ViewEmployees();
                    break;
                case 3:
                    employeeService.SortEmployees();
                    break;
                case 4:
                    employeeService.FindNthHighestSalary();
                    break;
                case 5:
                    employeeService.FindDuplicateNames();
                    break;
                case 6:
                    employeeService.ReverseEmployeeNames();
                    break;
                case 7:
                    employeeService.CalculateBonuses();
                    break;
                case 8:
                    isRunning = false;
                    Console.WriteLine("Thank you for using Employee Management System.");
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine();
        }
        while (isRunning);
    }

    private static void ShowMenu()
    {
        Console.WriteLine("===== Employee Management System =====");
        Console.WriteLine("1. Add Employee");
        Console.WriteLine("2. View Employees");
        Console.WriteLine("3. Sort Employees");
        Console.WriteLine("4. Find Nth Highest Salary");
        Console.WriteLine("5. Find Duplicate Names");
        Console.WriteLine("6. Reverse Employee Names");
        Console.WriteLine("7. Calculate Bonuses");
        Console.WriteLine("8. Exit");
        Console.Write("Enter your choice: ");
    }

    private static int ReadMenuChoice()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (input is null) return 8;
            if (int.TryParse(input, out int choice)) return choice;
            Console.Write("Enter a valid menu choice: ");
        }
    }
}
