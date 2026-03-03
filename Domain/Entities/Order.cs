using System;

namespace Domain.Entities;

public class Order
{
    public int id {get;set;}
    public int CustomerId {get;set;}
    public decimal Amount {get;set;}
    public DateTime CreatedAt {get;set;}
}
