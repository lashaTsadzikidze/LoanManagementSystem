using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Application.DTOs
{
    public class PaymentDto
    {
        [Required]
        public int LoanId { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }
    }
}