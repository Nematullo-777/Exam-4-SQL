using System;
using Domain.DTOs;

namespace Infrastructure.Interface;

public interface IExtraService
{
    List<GetOrdersOfCustomersDto> GetOrdersOfCustomers();
    GetCountOfOrdersDto GetCountOfOrders();
    GetCountOfCustomerOrdersDto GetCountOfCustomerOrders();
    List<GetthreeSumOfAmountCustomers> GetthreeSumOfAmountCustomers();
}
