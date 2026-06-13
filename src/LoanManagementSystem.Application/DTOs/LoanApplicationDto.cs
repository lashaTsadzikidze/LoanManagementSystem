using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Application.DTOs
{
    public class LoanApplicationDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Range(500, 50000)]
        public decimal Amount { get; set; }

        [Range(0.01, 100)]
        public decimal InterestRate { get; set; }

        [Range(6, 60)]
        public int TermMonths { get; set; }
    }
}