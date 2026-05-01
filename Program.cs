using Microsoft.Extensions.DependencyInjection;
using BankManagementSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using BankManagementSystem.Service.BankManagementSystem.Service;

namespace BankManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var services = new ServiceCollection();

            services.AddDbContext<BankDbContext>(options =>
                options.UseSqlServer("Server=.;Database=BankManagementSystemDB;Trusted_Connection=True;TrustServerCertificate=True;"));

            services.AddScoped<BankService>();

            var provider = services.BuildServiceProvider();

            using var scope = provider.CreateScope();
            var bankService = scope.ServiceProvider.GetRequiredService<BankService>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=======================================");
                Console.WriteLine("      BANK MANAGEMENT SYSTEM");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Add a new Customer");
                Console.WriteLine("2. Open a new Account for a Customer");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove an Account from a Customer");
                Console.WriteLine("5. List all Customers (with accounts)");
                Console.WriteLine("0. Exit");
                Console.Write("Select option: ");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            bankService.AddCustomer();
                            break;
                        case "2":
                            bankService.OpenAccount();
                            break;
                        case "3":
                            bankService.UpdateAccountStatus();
                            break;
                        case "4":
                            bankService.RemoveAccountFromCustomer();
                            break;
                        case "5":
                            bankService.ListCustomersWithAccounts();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }
    }
}
