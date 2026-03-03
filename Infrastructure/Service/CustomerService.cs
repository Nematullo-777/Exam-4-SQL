using System;
using Dapper;
using System.Runtime.InteropServices;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class CustomerService : ICustomerService
{
    DataContext context = new DataContext();
    public async Task AddCustomerAsync(Customer customer)
    {
        using var command = context.GetConnection();
        command.Open();

        var cmd = $"Insert into customers(fullname)values(@fullname)";
        await command.ExecuteAsync(cmd, new { fullname = customer.FullName });
    }

    public Task DeleteCustomerAsync(int id)
    {
        using var command = context.GetConnection();
        command.Open();

        var cmd = $"Delete from customers where id = @id";
        return command.ExecuteAsync(cmd, new { id });
    }

    public Task<Customer?> GetCustomerByIdAsync(int id)
    {
        using var command = context.GetConnection();
        command.Open();

        var cmd = $"Select * from customers where id = @id";
        return command.QueryFirstOrDefaultAsync<Customer>(cmd, new { id });
    }

    public Task<List<Customer>> GetCustomersAsync()
    {
        using var command = context.GetConnection();
        command.Open();

        List<Customer> customers = new List<Customer>();
        var cmd = $"Select * from customers";
        customers = command.Query<Customer>(cmd).ToList();
        return Task.FromResult(customers);
    }

    public async Task UpdateCustomer(int id, Customer customer)
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Update customers set fullname = @fullname where id = @id";
        await command.ExecuteAsync(cmd, new { fullname = customer.FullName, id });
    }
}
