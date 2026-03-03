using Infrastructure.Service;
using Domain.Entities;

CustomerService customerService = new CustomerService();
OrderService orderService = new OrderService();
ExtraService extraService = new ExtraService();

Customer customer1 = new Customer { FullName = "John Doe" };
await customerService.AddCustomerAsync(customer1);
Order order1 = new Order { CustomerId = customer1.Id, Amount = 100.50m, CreatedAt = DateTime.Now };
await orderService.CreateOrderAsync(order1);
foreach (var customer in await customerService.GetCustomersAsync())
{
    Console.WriteLine($"Customer ID: {customer.Id}, Full Name: {customer.FullName}");
}
foreach (var order in await orderService.GetOrdersAsync())
{
    Console.WriteLine($"Order ID: {order.id}, Customer ID: {order.CustomerId}, Amount: {order.Amount}, Created At: {order.CreatedAt}");
}
await customerService.DeleteCustomerAsync(customer1.Id);
await orderService.DeleteOrderAsync(order1.id);
foreach (var customer in await customerService.GetCustomersAsync())
{
    Console.WriteLine($"Customer ID: {customer.Id}, Full Name: {customer.FullName}");
}
foreach (var order in await orderService.GetOrdersAsync())
{
    Console.WriteLine($"Order ID: {order.id}, Customer ID: {order.CustomerId}, Amount: {order.Amount}, Created At: {order.CreatedAt}");
}
Console.WriteLine(await customerService.GetCustomerByIdAsync(2));
Console.WriteLine(await orderService.GetOrderByIdAsync(2));
foreach (var item in extraService.GetOrdersOfCustomers())
{
    Console.WriteLine($"Order ID: {item.OrderId}, Customer Name: {item.CustomerName}, Amount: {item.Amount}");
}
Console.WriteLine($"Count of Orders: {extraService.GetCountOfOrders().CountOrders}");
Console.WriteLine($"Count of Customer Orders: {extraService.GetCountOfCustomerOrders().CountOrder}");
foreach (var item in extraService.GetthreeSumOfAmountCustomers())
{
    Console.WriteLine($"Customer Name: {item.FullName}, Amount: {item.Amount}");
}