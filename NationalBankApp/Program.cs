using System;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NationalBankApp.Data;
using NationalBankApp.Enums;
using NationalBankApp.Models;

namespace NationalBankApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("      National Bank Management          ");
                Console.WriteLine("1 Add a new Customer");
                Console.WriteLine("2Open a new Account for a Customer");
                Console.WriteLine("3 Update Account Status (Active / Closed)");
                Console.WriteLine("4 Remove an Account from a Customer");
                Console.WriteLine("5 List all Customers (with accounts)");
                Console.WriteLine("0 Exit");
                Console.Write(" Enter choice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewCustomer(db);
                        Pause();
                        break;
                    case "2":
                        OpenNewAccount(db);
                        Pause();
                        break;
                    case "3":
                        UpdateAccountStatus(db);
                        Pause();
                        break;
                    case "4":
                        RemoveAccountFromCustomer(db);
                        Pause();
                        break;
                    case "5":
                        ListAllCustomers(db);
                        Pause();
                        break;
                    case "0":
                        Console.WriteLine("Closing connection and exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number from 0 to 5.");
                        Pause();
                        break;
                }
            }
        }

        static void AddNewCustomer(BankDbContext db)
        {
            Console.WriteLine("\nAdd New Customer");

            string fullName = ReadRequiredString("Full Name        : ");
            string nationalId = ReadRequiredString("National ID      : ");

            if (db.Customers.Any(c => c.NationalId == nationalId))
            {
                Console.WriteLine("Error: A customer with this National ID already exists.");
                return;
            }

            DateTime dob = ReadDate("Date of Birth (yyyy-MM-dd): ");
            string email = ReadRequiredString("Email            : ");
            string phone = ReadRequiredString("Phone            : ");
            string address = ReadRequiredString("Address          : ");

            Console.WriteLine("Customer Type:\n  1) Individual\n  2) Business");
            int typeChoice = ReadIntInRange("Choice: ", 1, 2);

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = (CustomerType)typeChoice
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
        }

        static void OpenNewAccount(BankDbContext db)
        {
            Console.WriteLine("\n--- Open New Account ---");

            string accountNumber = ReadRequiredString("Account Number: ");

            Console.WriteLine("Account Type:\n  1) Savings\n  2) Current\n  3) Business");
            int accTypeChoice = ReadIntInRange("Choice: ", 1, 3);

            string branchCode = ReadRequiredString("Branch Code   : ");
            int customerId = ReadInt("Customer Id   : ");

            Console.WriteLine("Ownership Role:\n  1) Primary\n  2) CoHolder");
            int roleChoice = ReadIntInRange("Choice: ", 1, 2);

            Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

            var branch = db.Branches.Find(branchCode);
            if (branch == null)
            {
                Console.WriteLine($"Error: Branch '{branchCode}' does not exist.");
                return;
            }

            var customer = db.Customers.Find(customerId);
            if (customer == null)
            {
                Console.WriteLine($"Error: Customer #{customerId} does not exist.");
                return;
            }

            var existingAccount = db.Accounts.Find(accountNumber);
            if (existingAccount == null)
            {
                existingAccount = new Account
                {
                    AccountNumber = accountNumber,
                    AccountType = (AccountType)accTypeChoice,
                    CurrentBalance = 0m,
                    OpeningDate = DateTime.Now,
                    BranchCode = branchCode
                };
                db.Accounts.Add(existingAccount);
            }
            else if (db.CustomerAccounts.Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber))
            {
                Console.WriteLine($"Error: Customer #{customerId} is already linked to account '{accountNumber}'.");
                return;
            }

            var link = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipStartDate = DateTime.Now,
                OwnershipType = (OwnershipType)roleChoice,
                AccountStatus = AccountStatus.Active
            };

            db.CustomerAccounts.Add(link);
            db.SaveChanges();

            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {(OwnershipType)roleChoice} owner.");
        }

        static void UpdateAccountStatus(BankDbContext db)
        {
            Console.WriteLine(" Update Account Status ");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id   : ");

            var link = db.CustomerAccounts.Find(customerId, accountNumber);
            if (link == null)
            {
                Console.WriteLine($"Error: No ownership link found for Customer #{customerId} and Account '{accountNumber}'.");
                return;
            }

            Console.WriteLine($"Current Status: {link.AccountStatus}");
            Console.WriteLine("New Status:\n  1) Active\n  2) Closed");
            int statusChoice = ReadIntInRange("Choice: ", 1, 2);

            link.AccountStatus = (AccountStatus)statusChoice;
            db.SaveChanges();

            Console.WriteLine($"Status updated to {link.AccountStatus}.");
        }

        static void RemoveAccountFromCustomer(BankDbContext db)
        {
            Console.WriteLine("\nRemove Account From Customer ");

            string accountNumber = ReadRequiredString("Account Number: ");
            int customerId = ReadInt("Customer Id   : ");

            var link = db.CustomerAccounts.Find(customerId, accountNumber);
            if (link == null)
            {
                Console.WriteLine($"Error: No ownership link found for Customer #{customerId} and Account '{accountNumber}'.");
                return;
            }

            db.CustomerAccounts.Remove(link);
            db.SaveChanges();
            Console.WriteLine("Ownership link deleted.");

            bool hasOtherOwners = db.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber);
            if (!hasOtherOwners)
            {
                var account = db.Accounts.Find(accountNumber);
                if (account != null)
                {
                    db.Accounts.Remove(account);
                    db.SaveChanges();
                    Console.WriteLine($"That was the last owner — account '{accountNumber}' was also removed.");
                }
            }
        }

        static void ListAllCustomers(BankDbContext db)
        {
            Console.WriteLine("ll Customers");

            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                .OrderBy(c => c.Id)
                .ToList();

            if (!customers.Any())
            {
                Console.WriteLine("No customers found.");
                return;
            }

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");
                if (!c.CustomerAccounts.Any())
                {
                    Console.WriteLine("   (no accounts)");
                }
                else
                {
                    foreach (var ca in c.CustomerAccounts)
                    {
                        Console.WriteLine($"   {ca.AccountNumber}  {ca.Account.AccountType,-10} Balance: {ca.Account.CurrentBalance,10:N2}  {ca.OwnershipType,-9} {ca.AccountStatus}");
                    }
                }
            }
        }

        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrEmpty(input))
                    return input;
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Invalid number. Please enter a valid integer.");
            }
        }

        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                    return value;
                Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    return date;
                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 2000-01-25).");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu");
            Console.ReadKey(true);
        }
    }
}