using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankManagementSystem.Data;
using BankManagementSystem.Models;
using global::BankManagementSystem.Data;
using global::BankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem.Service
{

    namespace BankManagementSystem.Service
    {
        public class BankService
        {
            private readonly BankDbContext _context;

            public BankService(BankDbContext context)
            {
                _context = context;
            }

            // ==========================================================
            // 1. Add Customer
            // ==========================================================
            public void AddCustomer()
            {
                Console.Clear();
                Console.WriteLine("=== Add New Customer ===");

                var customer = new Customer();
                DateTime  dob;

                Console.Write("Full Name: ");
                customer.FullName = Console.ReadLine();

                Console.Write("National ID: ");
                customer.NationalId = Console.ReadLine();

                Console.Write("Date of Birth (yyyy-mm-dd): ");
                while (!DateTime.TryParse(Console.ReadLine(),out dob))
                    Console.Write("Invalid date, try again: ");
                customer.DateOfBirth = dob;

                Console.Write("Email: ");
                customer.Email = Console.ReadLine();

                Console.Write("Phone Number: ");
                customer.PhoneNumber = Console.ReadLine();

                Console.Write("Address: ");
                customer.Address = Console.ReadLine();

                Console.Write("Customer Type (Individual / Business): ");
                customer.CustomerType = Console.ReadLine();

                _context.Customers.Add(customer);
                _context.SaveChanges();

                Console.WriteLine("Customer added successfully.");
            }

            // ==========================================================
            // 2. Open Account
            // ==========================================================
            public void OpenAccount()
            {
                Console.Clear();
                Console.WriteLine("=== Open New Account ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                if (_context.Accounts.Any(a => a.AccountNumber == accountNumber))
                {
                    Console.WriteLine("Account already exists.");
                    return;
                }

                Console.Write("Account Type: ");
                string accountType = Console.ReadLine();

                Console.Write("Branch Code: ");
                string branchCode = Console.ReadLine();

                var branch = _context.Branches.FirstOrDefault(b => b.Code == branchCode);
                if (branch == null)
                {
                    Console.WriteLine("Branch not found.");
                    return;
                }

                Console.Write("Customer Id: ");
                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid customer Id.");
                    return;
                }

                var customer = _context.Customers.FirstOrDefault(c => c.Id == customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    return;
                }

                Console.Write("Ownership Role (Primary / CoHolder): ");
                string ownershipRole = Console.ReadLine();

                var account = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = accountType,
                    OpeningDate = DateTime.Now,
                    CurrentBalance = 0,
                    BranchCode = branchCode
                };

                _context.Accounts.Add(account);

                var customerAccount = new CustomerAccount
                {
                    CustomerId = customerId,
                    AccountNumber = accountNumber,
                    OwnershipStartDate = DateTime.Now,
                    OwnershipType = ownershipRole,
                    AccountStatus = "Active"
                };

                _context.CustomerAccounts.Add(customerAccount);
                _context.SaveChanges();

                Console.WriteLine("Account opened successfully.");
            }

            // ==========================================================
            // 3. Update Account Status
            // ==========================================================
            public void UpdateAccountStatus()
            {
                Console.Clear();
                Console.WriteLine("=== Update Account Status ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Customer Id: ");
                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer Id.");
                    return;
                }

                var customerAccount = _context.CustomerAccounts
                    .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

                if (customerAccount == null)
                {
                    Console.WriteLine("Customer account relation not found.");
                    return;
                }

                customerAccount.AccountStatus =
                    customerAccount.AccountStatus == "Active" ? "Closed" : "Active";

                _context.SaveChanges();

                Console.WriteLine($"Account status updated to {customerAccount.AccountStatus}.");
            }

            // ==========================================================
            // 4. Remove Account From Customer
            // ==========================================================
            public void RemoveAccountFromCustomer()
            {
                Console.Clear();
                Console.WriteLine("=== Remove Account From Customer ===");

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                Console.Write("Customer Id: ");
                if (!int.TryParse(Console.ReadLine(), out int customerId))
                {
                    Console.WriteLine("Invalid Customer Id.");
                    return;
                }

                var customerAccount = _context.CustomerAccounts
                    .FirstOrDefault(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId);

                if (customerAccount == null)
                {
                    Console.WriteLine("Relationship not found.");
                    return;
                }

                _context.CustomerAccounts.Remove(customerAccount);
                _context.SaveChanges();

                Console.WriteLine("Account removed from customer successfully.");
            }

            // ==========================================================
            // 5. List Customers With Accounts
            // ==========================================================
            public void ListCustomersWithAccounts()
            {
                Console.Clear();
                Console.WriteLine("=== Customers With Accounts ===");

                var customers = _context.Customers
                    .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                    .ToList();

                foreach (var customer in customers)
                {
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine($"Customer ID   : {customer.Id}");
                    Console.WriteLine($"Name          : {customer.FullName}");
                    Console.WriteLine($"Type          : {customer.CustomerType}");
                    Console.WriteLine($"Phone         : {customer.PhoneNumber}");
                    Console.WriteLine($"Email         : {customer.Email}");
                    Console.WriteLine("Accounts:");

                    if (!customer.CustomerAccounts.Any())
                    {
                        Console.WriteLine("   No Accounts");
                    }
                    else
                    {
                        foreach (var ca in customer.CustomerAccounts)
                        {
                            Console.WriteLine($"   - Account No     : {ca.Account.AccountNumber}");
                            Console.WriteLine($"     Type           : {ca.Account.AccountType}");
                            Console.WriteLine($"     Balance        : {ca.Account.CurrentBalance}");
                            Console.WriteLine($"     Status         : {ca.AccountStatus}");
                            Console.WriteLine($"     Ownership      : {ca.OwnershipType}");
                            Console.WriteLine($"     Opened         : {ca.Account.OpeningDate:d}");
                            Console.WriteLine();
                        }
                    }
                }
            }
        }
    }
}
