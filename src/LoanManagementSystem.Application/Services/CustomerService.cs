using LoanManagementSystem.Application.DTOs;
using LoanManagementSystem.Domain.Entities;
using LoanManagementSystem.Domain.Interfaces;

namespace LoanManagementSystem.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerDto> CreateCustomerAsync(CustomerDto dto)
        {
            // Validate age
            var age = DateTime.UtcNow.Year - dto.BirthDate.Year;
            if (dto.BirthDate > DateTime.UtcNow.AddYears(-age)) age--;
            if (age < 18)
                throw new Exception("Customer must be at least 18 years old");

            var existing = await _customerRepository.GetByPersonalNumberAsync(dto.PersonalNumber);
            if (existing != null)
                throw new Exception("Customer with this PersonalNumber already exists");

            var customer = new Customer
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PersonalNumber = dto.PersonalNumber,
                BirthDate = dto.BirthDate,
                CreditScore = dto.CreditScore
            };

            await _customerRepository.AddAsync(customer);

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PersonalNumber = customer.PersonalNumber,
                BirthDate = customer.BirthDate,
                CreditScore = customer.CreditScore
            };
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PersonalNumber = customer.PersonalNumber,
                BirthDate = customer.BirthDate,
                CreditScore = customer.CreditScore
            };
        }

        public async Task<CustomerDto?> GetCustomerByPersonalNumberAsync(string personalNumber)
        {
            var customer = await _customerRepository.GetByPersonalNumberAsync(personalNumber);
            if (customer == null) return null;

            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PersonalNumber = customer.PersonalNumber,
                BirthDate = customer.BirthDate,
                CreditScore = customer.CreditScore
            };
        }
    }
}
