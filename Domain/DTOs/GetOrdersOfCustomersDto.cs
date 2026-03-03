using System;
using System.Security.Cryptography.X509Certificates;

namespace Domain.DTOs;

public class GetOrdersOfCustomersDto
{
    public int OrderId {get;set;}
    public string CustomerName {get;set;}="";
    public decimal Amount {get;set;}
    public DateTime CreatedAt {get;set;}
}
