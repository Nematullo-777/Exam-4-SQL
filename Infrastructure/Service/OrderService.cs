using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class OrderService : IOrderService
{
    DataContext context= new DataContext();
    public Task CreateOrderAsync(Order order)
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Insert into orders(customer_id,amount,created_at)values(@customer_id,@amount,@created_at)";
        return command.ExecuteAsync(cmd, new { customer_id = order.CustomerId, amount = order.Amount, created_at = order.CreatedAt });
    }

    public Task DeleteOrderAsync(int id)
    {
        using var command = context.GetConnection();
        command.Open();

        var cmd = $"Delete from orders where id = @id";
        return command.ExecuteAsync(cmd, new { id });
    }

    public Task<Order?> GetOrderByIdAsync(int id)
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Select * from orders where id = @id";
        return command.QueryFirstOrDefaultAsync<Order>(cmd, new { id });
    }

    public Task<List<Order>> GetOrdersAsync()
    {
        using var command = context.GetConnection();
        command.Open();

        List<Order> orders = new List<Order>();
        var cmd = $"Select * from orders";
        orders = command.Query<Order>(cmd).ToList();
        return Task.FromResult(orders);
    }

    public async Task UpdateOrder(int id, Order order)
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Update orders set customer_id = @customer_id, amount = @amount, created_at = @created_at where id = @id";
        await command.ExecuteAsync(cmd, new { customer_id = order.CustomerId, amount = order.Amount, created_at = order.CreatedAt, id });
    }
}
