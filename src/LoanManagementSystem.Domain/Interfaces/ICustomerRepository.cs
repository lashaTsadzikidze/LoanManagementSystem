using LoanManagementSystem.Domain.Entities;

namespace LoanManagementSystem.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer?> GetByPersonalNumberAsync(string personalNumber);
        Task AddAsync(Customer customer);
        Task UpdateAsync(Customer customer);
    }
}