# Employee Management System

Console-based C# assignment covering login, OOP, sorting, arrays, and string operations.

## Run

```bash
dotnet run
```

Use one of these hardcoded logins:

- `admin` / `1234`
- `user` / `pass`

Username is case insensitive. Password is case sensitive.

## Files

- `Program.cs` - main menu and application flow
- `Models/Employee.cs` - base class, static member, overloaded methods
- `Models/FullTimeEmployee.cs` - derived class with 20% bonus
- `Models/PartTimeEmployee.cs` - derived class with 5% bonus
- `Services/AuthService.cs` - login validation
- `Services/EmployeeService.cs` - employee operations
- `Services/SortingService.cs` - bubble, selection, and quick sort
- `ComplexityAnalysis.txt` - required complexity explanation
