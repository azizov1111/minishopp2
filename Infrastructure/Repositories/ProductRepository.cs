namespace Infrastructure.Repositories;
using Domain.Models;
using Npgsql;

public class ProductRepository
{
    public List<product>GetAllProducts()
    {
        List<product> products = new List<product>();
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("SELECT * FROM products", connection))
            {
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        product product = new product
                        {
                            id = reader.GetInt32(0),
                            name = reader.GetString(1),
                            price = reader.GetDecimal(2),
                            quantity = reader.GetInt32(3),
                            categoryId = reader.GetInt32(4)
                        };
                        products.Add(product);
                    }
                }
            }
        }
        return products;
    }

    public product GetProductById(int id)
    {
        product product = null;
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("SELECT * FROM products WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        product = new product
                        {
                            id = reader.GetInt32(0),
                            name = reader.GetString(1),
                            price = reader.GetDecimal(2),
                            quantity = reader.GetInt32(3),
                            categoryId = reader.GetInt32(4)
                        };
                    }
                }
            }
        }
        return product;
    }
    public void AddProduct(product product)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("INSERT INTO products (name, price, quantity, category_id) VALUES (@name, @price, @quantity, @category_id)", connection))
            {
                command.Parameters.AddWithValue("@name", product.name);
                command.Parameters.AddWithValue("@price", product.price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@category_id", product.categoryId);
                command.ExecuteNonQuery();
            }
        }
    }
    public void UpdateProduct(product product)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("UPDATE products SET name = @name, price = @price, quantity = @quantity, category_id = @category_id WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", product.id);
                command.Parameters.AddWithValue("@name", product.name);
                command.Parameters.AddWithValue("@price", product.price);
                command.Parameters.AddWithValue("@quantity", product.quantity);
                command.Parameters.AddWithValue("@category_id", product.categoryId);
                command.ExecuteNonQuery();
            }
        }
    }

    public void DeleteProduct(int id)
    {
        using (var connection = Database.Connection())
        {
            connection.Open();
            using (var command = new NpgsqlCommand("DELETE FROM products WHERE id = @id", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}