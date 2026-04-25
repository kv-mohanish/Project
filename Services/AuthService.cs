namespace EmployeeManagementSystem.Services;

public class AuthService
{
    public bool Login()
    {
        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? string.Empty;

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (ValidateUser(username, password))
            {
                Console.WriteLine($"Login Successful! Welcome {username.ToLower()}");
                return true;
        }

            attempts++;
            Console.WriteLine($"Invalid login. Attempts left: {3 - attempts}");
        }

        Console.WriteLine("Account Locked!");
        return false;
    }

    public bool ValidateUser(string username, string password)
    {
        string normalizedUsername = username.ToLower();

        if (normalizedUsername == "admin" && password == "1234")
        {
            return true;
        }

        if (normalizedUsername == "user" && password == "pass")
        {
            return true;
        }

        return false;
    }
}
