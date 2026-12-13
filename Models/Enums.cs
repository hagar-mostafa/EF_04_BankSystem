using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System.Models
{
    public enum AccountType { Savings, Current, Business }
    public enum CustomerType { Individual, Business }
    public enum TransactionType { Deposit, Withdrawal, Transfer }
    public enum OwnershipType { Primary, CoHolder }
    public enum AccountStatus { Active, Closed }
}
