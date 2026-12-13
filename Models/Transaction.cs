using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System.Models
{

    public class Transaction
    {
        public int TransactionNumber { get; set; }   // primary key
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; }
        public string? Note { get; set; }            //nullable => as it's optional

        public string AccountNumber { get; set; } = null!;   // required FK
        public Account Account { get; set; } = null!; // navigation property => to access the account details
    }
}
