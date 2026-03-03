using System;

namespace Domain.DTOs;

public class GetCountOfCustomerOrdersDto
{
    public string CustomerName {get;set;} ="";
    public int CountOrder {get;set;}
}
