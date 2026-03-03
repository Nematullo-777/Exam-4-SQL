using System;
using Domain.Entities;

namespace Infrastructure.Interface;

public interface IOrderService
{
    Task CreateOrderAsync(Order order);
    Task UpdateOrder(int id,Order order);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<List<Order>> GetOrdersAsync();
    Task DeleteOrderAsync(int id);
}
