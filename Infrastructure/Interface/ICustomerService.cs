using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface ICustomerService
{
    Task AddCustomerAsync(Customer customer);
    Task UpdateCustomer(int id,Customer customer);
    Task<Customer?> GetCustomerByIdAsync(int id);
    Task<List<Customer>> GetCustomersAsync();
    Task DeleteCustomerAsync(int id);
}
