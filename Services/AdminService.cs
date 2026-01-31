using System;
using LaptopShopManagement.Data;
using LaptopShopManagement.Models;

namespace LaptopShopManagement.Services
{
    public class AdminService
    {
        private LaptopRepository repo = new LaptopRepository();

        public void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Admin Menu ---");
                Console.WriteLine("1. Add Laptop");
                Console.WriteLine("2. View Laptops");
                Console.WriteLine("3. Delete Laptop");
                Console.WriteLine("4. Exit");
                Console.Write("Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddLaptop();
                        break;
                    case 2:
                        ViewLaptops();
                        break;
                    case 3:
                        DeleteLaptop();
                        break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }


        public void CustomerMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Customer Menu ---");
                Console.WriteLine("1. View Laptops");
                Console.WriteLine("2. Search Laptop");
                Console.WriteLine("3. Exit");
                Console.Write("Choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                    ViewLaptops();
                else if (choice == 2)
                    SearchLaptop();
                else if (choice == 3)
                    return;
                else
                    Console.WriteLine("Invalid choice");
            }
        }

        public void AddLaptop()
        {
            Laptop laptop = new Laptop();

            Console.Write("Brand: ");
            laptop.Brand = Console.ReadLine();

            Console.Write("Model: ");
            laptop.Model = Console.ReadLine();

            Console.Write("Price: ");
            laptop.Price = InputHelper.ReadDouble("Price: ");

            Console.Write("Stock: ");
            laptop.Stock = InputHelper.ReadInt("Stock: ");


            repo.AddLaptop(laptop);
            Console.WriteLine("Laptop added successfully!");
        }
        public void DeleteLaptop()
        {
            Console.Write("Enter Laptop ID to delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            repo.DeleteLaptop(id);
            Console.WriteLine("Laptop deleted successfully!");
        }
        
        public void SearchLaptop()
        {
            Console.Write("Enter brand or model to search: ");
            string keyword = Console.ReadLine();

            var laptops = repo.SearchLaptops(keyword);

            if (laptops.Count == 0)
            {
                Console.WriteLine("No laptops found.");
                return;
            }

            foreach (var l in laptops)
            {
                Console.WriteLine($"{l.Id} | {l.Brand} | {l.Model} | ₹{l.Price} | Stock: {l.Stock}");
            }
        }

        public void ViewLaptops()
        {
            var laptops = repo.GetAllLaptops();
            foreach (var l in laptops)
            {
                Console.WriteLine($"{l.Id} | {l.Brand} | {l.Model} | {l.Price} | {l.Stock}");
            }
        }
    }
}
