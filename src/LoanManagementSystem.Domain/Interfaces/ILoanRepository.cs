using LoanManagementSystem.Domain.Entities;

namespace LoanManagementSystem.Domain.Interfaces
{
    public interface ILoanRepository
    {
        Task<Loan?> GetByIdAsync(int id);
        Task<IEnumerable<Loan>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(Loan loan);
        Task UpdateAsync(Loan loan);
    }
}