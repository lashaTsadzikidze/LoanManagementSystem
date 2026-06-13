using LoanManagementSystem.Domain.Entities;
using LoanManagementSystem.Domain.Interfaces;
using LoanManagementSystem.Infrastructure.Data;

namespace LoanManagementSystem.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }
    }
}