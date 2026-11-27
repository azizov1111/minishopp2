using Domain.Models;

namespace Domain.Interfaces;

public interface IProductRepository
{
    void AddProduct (product product);
    void UpdateCategory (product product);
    void DeleteProduct (int id);
    void GetProduct (int id );
    List<product>GetProducts();
}
