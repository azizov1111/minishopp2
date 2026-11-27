using Domain.Models;
using Npgsql;

namespace Infrastructure.Repositories;

public class CategoryRepository
{
    public List<category> GetAllCategories()
    {
        List<category> categories = new List<category>();
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("SELECT * FROM categories", connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        category category = new category
                        {
                            id = reader.GetInt32(0),
                            name = reader.GetString(1)
                        };
                        categories.Add(category);
                    }
                }
            }
        }
        return categories;
    }
    public category GetCategoryById(int id)
    {
        category category = null;
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("SELECT * FROM categories WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        category = new category
                        {
                            id = reader.GetInt32(0),
                            name = reader.GetString(1)
                        };
                    }
                }
            }
        }
        return category;
    }
    public void AddCategory(category category)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("INSERT INTO categories (name) VALUES (@name)", connection))
            {
                command.Parameters.AddWithValue("@name", category.name);
                command.ExecuteNonQuery();
            }
        }
    }
    public void UpdateCategory(category category)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("UPDATE categories SET name = @name WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@name", category.name);
                command.Parameters.AddWithValue("@id", category.id);
                command.ExecuteNonQuery();
            }
        }
    }
    public void DeleteCategory(int id)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("DELETE FROM categories WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}