using System;
using System.ComponentModel.DataAnnotations;

namespace LoanManagementSystem.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string PersonalNumber { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public int CreditScore { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}