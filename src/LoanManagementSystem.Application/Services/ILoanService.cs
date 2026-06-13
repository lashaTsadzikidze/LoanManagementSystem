using LoanManagementSystem.Application.DTOs;

namespace LoanManagementSystem.Application.Services
{
    public interface ILoanService
    {
        Task<LoanDto> CreateLoanApplicationAsync(LoanCreateDto dto);
        Task<LoanDto> GetLoanByIdAsync(int id);
        Task<IEnumerable<LoanDto>> GetCustomerLoansAsync(int customerId);
    }
}