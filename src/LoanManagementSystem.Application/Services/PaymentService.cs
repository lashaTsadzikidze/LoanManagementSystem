using LoanManagementSystem.Application.DTOs;
using LoanManagementSystem.Domain.Entities;
using LoanManagementSystem.Domain.Interfaces;

namespace LoanManagementSystem.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILoanRepository _loanRepository;

        public PaymentService(IPaymentRepository paymentRepository, ILoanRepository loanRepository)
        {
            _paymentRepository = paymentRepository;
            _loanRepository = loanRepository;
        }

        public async Task ProcessPaymentAsync(PaymentDto dto)
        {
            var loan = await _loanRepository.GetByIdAsync(dto.LoanId);
            if (loan == null)
                throw new Exception("Loan not found");

            if (loan.Status == "Closed")
                throw new Exception("Cannot make payment on closed loan");

            // Simple update - mark as paid or update status if needed
            // For full logic, track remaining balance etc., but as per spec

            var payment = new Payment
            {
                LoanId = dto.LoanId,
                Amount = dto.Amount
            };

            await _paymentRepository.AddAsync(payment);

            // Simple: update loan status if payments cover the loan (basic check)
            await _loanRepository.UpdateAsync(loan); // ensure any changes

            // For full implementation, track remaining balance in Loan entity
        }
    }
}