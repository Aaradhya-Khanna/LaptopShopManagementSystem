using LaptopShopManagement.Data;
using LaptopShopManagement.Models;
using LaptopShopManagement.Services;

class Program
{
    static void Main()
    {
        DBUtility.InitializeDatabase();
        Console.WriteLine("=== Laptop Shop Management ===");
        Console.WriteLine("1. Admin Login");
        Console.WriteLine("2. Customer Login");
        Console.Write("Choose option: ");

        int choice = Convert.ToInt32(Console.ReadLine());
        AdminService service = new AdminService();
        AuthService auth = new AuthService();
        if (choice == 1)
        {
            if (auth.AdminLogin())
                RunApp(UserRole.Admin);
            else
                Console.WriteLine("Invalid credentials");
        }
        else if (choice == 2)
            RunApp(UserRole.Customer);
        else
            Console.WriteLine("Invalid option");
    }

    static void RunApp(UserRole role)
    {
        AdminService service = new AdminService();

        if (role == UserRole.Admin)
            service.AdminMenu();
        else
            service.CustomerMenu();
    }

}
