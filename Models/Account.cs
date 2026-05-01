using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    public class Account
    {
        [Key]
        [StringLength(30)]
        public string AccountNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountType { get; set; }   // Savings / Current / Business

        public DateTime OpeningDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentBalance { get; set; }

        // FK -> Branch
        [Required]
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
