using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LoanManagementSystem.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        [ForeignKey("Loan")]
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }
}