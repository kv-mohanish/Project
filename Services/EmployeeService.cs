using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services;

public class EmployeeService
{
    private const int MaximumEmployees = 100;
    private readonly Employee[] employees = new Employee[MaximumEmployees];
    private readonly SortingService sortingService = new SortingService();
    private int employeeCount;

    public void AddEmployee()
    {
        if (employeeCount == MaximumEmployees)
        {
            Console.WriteLine("Employee storage is full.");
            return;
        }

        Console.Write("Enter employee id: ");
        int id = ReadInt();
        if (id <= 0 || employees.Take(employeeCount).Any(employee => employee.Id == id))
        {
            Console.WriteLine("Employee ID must be positive and unique.");
            return;
        }

        Console.Write("Enter employee name: ");
        string name = ReadRequiredText();

        Console.Write("Enter salary: ");
        decimal salary = ReadDecimal();

        Console.WriteLine("Choose employee type:");
        Console.WriteLine("1. Full-Time");
        Console.WriteLine("2. Part-Time");
        Console.Write("Enter choice: ");
        int typeChoice = ReadInt();

        if (typeChoice == 1)
        {
            employees[employeeCount] = new FullTimeEmployee(id, name, salary);
        }
        else if (typeChoice == 2)
        {
            employees[employeeCount] = new PartTimeEmployee(id, name, salary);
        }
        else
        {
            Console.WriteLine("Invalid type. Employee was not added.");
            return;
        }

        employeeCount++;
        Console.WriteLine("Employee added successfully.");
    }

    public void ViewEmployees()
    {
        if (!HasEmployees())
        {
            return;
        }

        Console.WriteLine($"Company: {Employee.CompanyName}");
        Console.WriteLine("Id    | Name                 |     Salary | Type");
        Console.WriteLine("------------------------------------------------------");

        for (int i = 0; i < employeeCount; i++)
        {
            employees[i].DisplayDetails();
        }
    }

    public void SortEmployees()
    {
        if (!HasEmployees())
        {
            return;
        }

        Console.WriteLine("Choose sorting algorithm:");
        Console.WriteLine("1. Bubble Sort");
        Console.WriteLine("2. Selection Sort");
        Console.WriteLine("3. Quick Sort");
        Console.Write("Enter choice: ");
        int choice = ReadInt();

        if (choice == 1)
        {
            sortingService.BubbleSort(employees, employeeCount);
            Console.WriteLine("Employees sorted by salary using Bubble Sort.");
        }
        else if (choice == 2)
        {
            sortingService.SelectionSort(employees, employeeCount);
            Console.WriteLine("Employees sorted by salary using Selection Sort.");
        }
        else if (choice == 3)
        {
            sortingService.QuickSort(employees, 0, employeeCount - 1);
            Console.WriteLine("Employees sorted by salary using Quick Sort.");
        }
        else
        {
            Console.WriteLine("Invalid sorting choice.");
            return;
        }

        ViewEmployees();
    }

    public void FindNthHighestSalary()
    {
        if (!HasEmployees())
        {
            return;
        }

        Console.Write("Enter n: ");
        int n = ReadInt();

        if (n <= 0 || n > employeeCount)
        {
            Console.WriteLine("Invalid value of n.");
            return;
        }

        Employee[] sortedEmployees = sortingService.CopyEmployees(employees, employeeCount);
        sortingService.QuickSort(sortedEmployees, 0, employeeCount - 1);

        Console.WriteLine($"{n} highest salary: {sortedEmployees[n - 1].Salary:C}");
    }

    public void FindDuplicateNames()
    {
        if (!HasEmployees())
        {
            return;
        }

        bool foundDuplicate = false;
        Console.Write("Duplicate Names: ");

        for (int i = 0; i < employeeCount; i++)
        {
            bool alreadyPrinted = false;

            for (int previous = 0; previous < i; previous++)
            {
                if (StringsEqualIgnoreCase(employees[i].Name, employees[previous].Name))
                {
                    alreadyPrinted = true;
                    break;
                }
            }

            if (alreadyPrinted)
            {
                continue;
            }

            bool isDuplicate = false;
            for (int j = i + 1; j < employeeCount; j++)
            {
                if (StringsEqualIgnoreCase(employees[i].Name, employees[j].Name))
                {
                    isDuplicate = true;
                    break;
                }
            }

            if (isDuplicate)
            {
                if (foundDuplicate)
                {
                    Console.Write(", ");
                }

                Console.Write(employees[i].Name);
                foundDuplicate = true;
            }
        }

        if (!foundDuplicate)
        {
            Console.Write("None");
        }

        Console.WriteLine();
    }

    public void ReverseEmployeeNames()
    {
        if (!HasEmployees())
        {
            return;
        }

        Console.WriteLine("Reversed Employee Names:");

        for (int i = 0; i < employeeCount; i++)
        {
            string reversedName = ReverseWords(employees[i].Name);
            Console.WriteLine($"{employees[i].Name} -> {reversedName}");
        }
    }

    public void CalculateBonuses()
    {
        if (!HasEmployees())
        {
            return;
        }

        Console.WriteLine("Employee Bonuses:");

        for (int i = 0; i < employeeCount; i++)
        {
            Employee employee = employees[i]; // Base class reference demonstrates polymorphism.
            Console.WriteLine($"{employee.Name,-20} | {employee.GetEmployeeType(),-10} | Bonus: {employee.CalculateBonus():C}");
        }
    }

    private bool HasEmployees()
    {
        if (employeeCount == 0)
        {
            Console.WriteLine("No employees available.");
            return false;
        }

        return true;
    }

    private int ReadInt()
    {
        int value;

        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Enter a valid number: ");
        }

        return value;
    }

    private decimal ReadDecimal()
    {
        decimal value;

        while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0)
        {
            Console.Write("Enter a valid salary: ");
        }

        return value;
    }

    private string ReadRequiredText()
    {
        string value = Console.ReadLine() ?? string.Empty;

        while (value.Trim() == string.Empty)
        {
            Console.Write("Value cannot be empty. Enter again: ");
            value = Console.ReadLine() ?? string.Empty;
        }

        return value.Trim();
    }

    private string ReverseWords(string name)
    {
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int start = 0, end = words.Length - 1; start < end; start++, end--)
        {
            string temporary = words[start];
            words[start] = words[end];
            words[end] = temporary;
        }

        return string.Join(" ", words);
    }

    private bool StringsEqualIgnoreCase(string first, string second)
    {
        return string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
    }
}
