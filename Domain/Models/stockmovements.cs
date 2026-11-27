using System.Data;

namespace Domain.Models;

public class stockmovements
{
    public int id {get;set;}
    public int productId{get;set;}
     public int changeqty {get;set;}
     public DateTime movedat{get;set;}
    
}
