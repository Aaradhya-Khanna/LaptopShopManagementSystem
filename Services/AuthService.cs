namespace LaptopShopManagement.Services
{
    public class AuthService
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        public bool AdminLogin()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            return username == AdminUsername && password == AdminPassword;
        }
    }
}
