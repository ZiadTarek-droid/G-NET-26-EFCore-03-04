using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public string AccountNumber { get; set; }
        public Account Account { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        [Required]
        [StringLength(50)]
        public string OwnershipType { get; set; }   // Primary / CoHolder

        [Required]
        [StringLength(20)]
        public string AccountStatus { get; set; }   // Active / Closed
    }
}
