using System;
using Microsoft.EntityFrameworkCore;
using NationalBankApp.Enums;
using NationalBankApp.Models;

namespace NationalBankApp.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=NationalBankDb;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);

            modelBuilder.Entity<Branch>().HasData(
                new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "Downtown, Cairo", PhoneNumber = "0225551111" },
                new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "Corniche, Alexandria", PhoneNumber = "0348882222" }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager { Id = 1, FullName = "Khaled Mansour", Email = "khaled@nbank.com", PhoneNumber = "01001112222", HireDate = new DateTime(2020, 3, 1), BranchCode = "CAI-01" },
                new Manager { Id = 2, FullName = "Heba Salem", Email = "heba@nbank.com", PhoneNumber = "01003334444", HireDate = new DateTime(2021, 7, 15), BranchCode = "ALX-01" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, FullName = "Ahmed Ali", NationalId = "29501011234567", DateOfBirth = new DateTime(1995, 1, 1), Email = "ahmed@mail.com", PhoneNumber = "01012345678", Address = "Nasr City, Cairo", CustomerType = CustomerType.Individual },
                new Customer { Id = 2, FullName = "Nile Trading LLC", NationalId = "90011223344556", DateOfBirth = new DateTime(2015, 5, 10), Email = "info@niletrading.com", PhoneNumber = "01223456789", Address = "Smouha, Alexandria", CustomerType = CustomerType.Business }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account { AccountNumber = "2001-CUR", CurrentBalance = 15400.00m, AccountType = AccountType.Current, OpeningDate = new DateTime(2024, 1, 10), BranchCode = "CAI-01" },
                new Account { AccountNumber = "3000-BUS", CurrentBalance = 120000.00m, AccountType = AccountType.Business, OpeningDate = new DateTime(2024, 2, 20), BranchCode = "ALX-01" }
            );

            modelBuilder.Entity<CustomerAccount>().HasData(
                new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipStartDate = new DateTime(2024, 1, 10), OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active },
                new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipStartDate = new DateTime(2024, 2, 20), OwnershipType = OwnershipType.Primary, AccountStatus = AccountStatus.Active }
            );
        }
    }
}