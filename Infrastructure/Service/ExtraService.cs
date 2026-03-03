using System;
using Dapper;
using Domain.DTOs;
using Infrastructure.Context;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class ExtraService : IExtraService
{
    DataContext context = new DataContext();
    public GetCountOfCustomerOrdersDto GetCountOfCustomerOrders()
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Select count(*) from customers c inner join orders o on c.id = o.customer_id";
        var count = command.QueryFirstOrDefault<int>(cmd);
        return new GetCountOfCustomerOrdersDto { CountOrder = count };
    }

    public GetCountOfOrdersDto GetCountOfOrders()
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Select count(*) from orders";
        var count = command.QueryFirstOrDefault<int>(cmd);
        return new GetCountOfOrdersDto { CountOrders = count };
    }

    public List<GetOrdersOfCustomersDto> GetOrdersOfCustomers()
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Select c.id,c.fullname, o.amount from customers c inner join orders o on c.id = o.customer_id";
        var result = command.Query<GetOrdersOfCustomersDto>(cmd).ToList();
        return result;
    }

    public List<GetthreeSumOfAmountCustomers> GetthreeSumOfAmountCustomers()
    {
        using var command = context.GetConnection();
        command.Open();
        var cmd = $"Select c.fullname, o.amount from customers c inner join orders o on c.id = o.customer_id order by o.amount desc limit 3";
        var result = command.Query<GetthreeSumOfAmountCustomers>(cmd).ToList();
        return result;
    }
}
