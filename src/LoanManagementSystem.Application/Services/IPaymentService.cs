using LoanManagementSystem.Application.DTOs;

namespace LoanManagementSystem.Application.Services
{
    public interface IPaymentService
    {
        Task ProcessPaymentAsync(PaymentDto dto);
    }
}