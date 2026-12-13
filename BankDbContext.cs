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


        }
    }
}
