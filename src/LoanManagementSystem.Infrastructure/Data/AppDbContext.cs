using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Domain.Entities;

namespace LoanManagementSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.PersonalNumber)
                .IsUnique();

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Customer)
                .WithMany()
                .HasForeignKey(l => l.CustomerId);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Loan)
                .WithMany()
                .HasForeignKey(p => p.LoanId);
        }
    }
}