using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System.Models
{

    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!; // navigation property => to access the customer details

        public string AccountNumber { get; set; } = null!;
        public Account Account { get; set; } = null!; //navigation property => to access the account details
        //Relational Attributes 
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
