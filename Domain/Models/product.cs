namespace Domain.Models;

public class product
{
    public int id {get;set;}
    public string name {get;set;}=null!;
    public decimal price {get;set;}
    public int categoryId {get;set;}
    public int  quantity {get;set;}


}
