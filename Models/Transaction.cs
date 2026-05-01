using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; }   // Deposit / Withdrawal / Transfer / Payment

        [StringLength(250)]
        public string Note { get; set; }

        // FK -> Account
        [Required]
        public string AccountNumber { get; set; }
        public Account Account { get; set; }
    }
}
