using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Models
{
    public class Branch
    {
        [Key]
        [StringLength(20)]
        public string Code { get; set; }   // PK

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        // One-to-One with Manager
        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        // One-to-Many with Account
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}
