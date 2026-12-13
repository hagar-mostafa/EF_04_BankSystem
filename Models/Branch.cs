using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_04_Bank_System.Models
{

    public class Branch
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public Manager Manager { get; set; } = null!;
        public ICollection<Account> Accounts { get; set; } = new List<Account>();

    }
}
