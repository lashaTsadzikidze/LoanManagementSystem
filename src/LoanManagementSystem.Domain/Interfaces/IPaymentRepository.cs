using LoanManagementSystem.Domain.Entities;

namespace LoanManagementSystem.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
    }
}