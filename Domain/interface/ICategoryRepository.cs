using Domain.Models;

namespace Domain.interfaces;

public interface ICategoryRepository
{
     void AddCategory(category category);
    void UpdateCategory(int id );
    void Category (int id);
    List<category>GetCategories();
}
