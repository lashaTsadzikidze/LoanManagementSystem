using LoanManagementSystem.Application.DTOs;
using LoanManagementSystem.Domain.Entities;
using LoanManagementSystem.Domain.Interfaces;

namespace LoanManagementSystem.Application.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ICustomerRepository _customerRepository;

        public LoanService(ILoanRepository loanRepository, ICustomerRepository customerRepository)
        {
            _loanRepository = loanRepository;
            _customerRepository = customerRepository;
        }

        public async Task<LoanDto> CreateLoanApplicationAsync(LoanCreateDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                throw new Exception("Customer not found");

            // Age validation
            var age = DateTime.UtcNow.Year - customer.BirthDate.Year;
            if (customer.BirthDate > DateTime.UtcNow.AddYears(-age)) age--;
            if (age < 18)
                throw new Exception("Customer must be at least 18 years old");

            // Credit score
            string status = customer.CreditScore < 300 ? "Rejected" : "Approved";

            var loan = new Loan
            {
                CustomerId = dto.CustomerId,
                Amount = dto.Amount,
                InterestRate = dto.InterestRate,
                TermMonths = dto.TermMonths,
                Status = status,
                MonthlyPayment = CalculateMonthlyPayment(dto.Amount, dto.InterestRate, dto.TermMonths)
            };

            await _loanRepository.AddAsync(loan);

            return new LoanDto
            {
                Id = loan.Id,
                CustomerId = loan.CustomerId,
                Amount = loan.Amount,
                InterestRate = loan.InterestRate,
                TermMonths = loan.TermMonths,
                MonthlyPayment = loan.MonthlyPayment,
                Status = loan.Status,
                CreatedAt = loan.CreatedAt
            };
        }

        private decimal CalculateMonthlyPayment(decimal amount, decimal interestRate, int termMonths)
        {
            // Simple PMT formula
            decimal monthlyRate = interestRate / 12 / 100; // assuming % 
            if (monthlyRate == 0) return amount / termMonths;

            decimal power = (decimal)Math.Pow(1 + (double)monthlyRate, termMonths);
            return amount * (monthlyRate * power) / (power - 1);
        }

        public async Task<LoanDto> GetLoanByIdAsync(int id)
        {
            var loan = await _loanRepository.GetByIdAsync(id);
            if (loan == null) throw new Exception("Loan not found");

            return new LoanDto
            {
                Id = loan.Id,
                CustomerId = loan.CustomerId,
                Amount = loan.Amount,
                InterestRate = loan.InterestRate,
                TermMonths = loan.TermMonths,
                MonthlyPayment = loan.MonthlyPayment,
                Status = loan.Status,
                CreatedAt = loan.CreatedAt
            };
        }

        public async Task<IEnumerable<LoanDto>> GetCustomerLoansAsync(int customerId)
        {
            var loans = await _loanRepository.GetByCustomerIdAsync(customerId);
            return loans.Select(l => new LoanDto
            {
                Id = l.Id,
                CustomerId = l.CustomerId,
                Amount = l.Amount,
                InterestRate = l.InterestRate,
                TermMonths = l.TermMonths,
                MonthlyPayment = l.MonthlyPayment,
                Status = l.Status,
                CreatedAt = l.CreatedAt
            });
        }
    }
}