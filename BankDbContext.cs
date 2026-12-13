using EF_04_Bank_System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<CustomerAccount> CustomerAccounts => Set<CustomerAccount>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=localhost;Database=BankSystem;Trusted_Connection=True; TrustServerCertificate=True");
        }
        // Fluent API 
        protected override void OnModelCreating(ModelBuilder builder)
        {
            //---------Branch Entity configuration -----------
                builder.Entity<Branch>(e =>
                                {
                                    e.HasKey(b => b.Code);
                                    e.Property(b => b.Code).HasMaxLength(20).IsRequired();
                                    e.Property(b => b.Name).HasMaxLength(100).IsRequired();
                                    e.Property(b => b.Address).HasMaxLength(250).IsRequired();
                                    e.Property(b => b.PhoneNumber).HasMaxLength(20).IsRequired();
          // 1:1, mandatory: Manager
          e.OwnsOne (b => b.Manager, m =>
         {
             //----Manager Entity configuration -----------
             m.Property(x => x.Id).HasColumnName("ManagerId").UseIdentityColumn();
             m.HasIndex(x => x.Id).IsUnique();
             m.Property(x => x.FullName).HasMaxLength(100);
             m.Property(x => x.Email).HasMaxLength(150);
             m.Property(x => x.PhoneNumber).HasMaxLength(20);
         });
e.Navigation(b => b.Manager).IsRequired();
      });

            // ------ Customer configuration------------------
           builder.Entity<Customer>(e =>
            {
                e.Property(c => c.FullName).HasMaxLength(100);
                e.Property(c => c.NationalId).HasMaxLength(20);
                e.HasIndex(c => c.NationalId).IsUnique();
                e.Property(c => c.Email).HasMaxLength(150);
                e.Property(c => c.PhoneNumber).HasMaxLength(20);
                e.Property(c => c.Address).HasMaxLength(250);
                e.Property(c => c.CustomerType).HasConversion<string>().HasMaxLength(20);
            });

            //--------Account configuration------------------
            builder.Entity<Account>(e =>
            {
                e.HasKey(a => a.AccountNumber);
                e.Property(a => a.AccountNumber).HasMaxLength(30);
                e.Property(a => a.CurrentBalance).HasPrecision(18, 2);
                e.Property(a => a.AccountType).HasConversion<string>().HasMaxLength(20);

                // Branch 1:M Account Mandatory from Account side
                e.HasOne(a => a.Branch)
                 .WithMany(b => b.Accounts)
                 .HasForeignKey(a => a.BranchCode)
                 .IsRequired()
                 // using restrict => Delete is blocked while dependents exist and Safe choice for important data
                 .OnDelete(DeleteBehavior.Restrict);
            });


            //-------------Transaction configuration------------------
            builder.Entity<Transaction>(e =>
            {
                e.HasKey(t => t.TransactionNumber);
                e.Property(t => t.Amount).HasPrecision(18, 2);
                e.Property(t => t.TransactionType).HasConversion<string>().HasMaxLength(20);
                e.Property(t => t.Note).HasMaxLength(500);

                // Account 1:M Transaction Mandtory from Many
                e.HasOne(t => t.Account)
                 .WithMany(a => a.Transactions)
                 .HasForeignKey(t => t.AccountNumber)
                 .IsRequired()
                 // using restrict because when transaction is deleted, the account should not be deleted and Safe choice for important data
                 .OnDelete(DeleteBehavior.Restrict);
            });

            //----------CustomerAccount configuration------------------
            builder.Entity<CustomerAccount>(e =>
            {
                // handle relational attributes and composite key
                e.HasKey(ca => new { ca.CustomerId, ca.AccountNumber }); // composite key has 2 primary keys
                e.Property(ca => ca.OwnershipType).HasConversion<string>().HasMaxLength(20);
                e.Property(ca => ca.AccountStatus).HasConversion<string>().HasMaxLength(20);

                // Customer M:N Account through CustomerAccount
                e.HasOne(ca => ca.Customer)
                 .WithMany(c => c.CustomerAccounts)
                 .HasForeignKey(ca => ca.CustomerId);

                e.HasOne(ca => ca.Account)
                 .WithMany(a => a.CustomerAccounts)
                 .HasForeignKey(ca => ca.AccountNumber);
            });

        }
    }
}
