using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Domain.Entities
{
    public class Loan
    {
        public int Id { get; set; }

        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        [Range(500, 50000)]
        public decimal Amount { get; set; }

        public decimal InterestRate { get; set; }

        [Range(6, 60)]
        public int TermMonths { get; set; }

        public decimal MonthlyPayment { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Closed, Overdue

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}