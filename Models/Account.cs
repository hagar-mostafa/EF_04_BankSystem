using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System.Models
{
  
    public class Account
    {
        public string AccountNumber { get; set; } = null!;   // primary key
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        public string BranchCode { get; set; } = null!;      // required FK
        public Branch Branch { get; set; } = null!;         // navigation property => to access the branch details
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>(); 
    }
}
