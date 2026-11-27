
using Npgsql;

namespace MiniShop.Services;

public class StockService
{
    public string RegisterSale(int productId, int qty)
    {
        if (qty <= 0)
            return "Quantity must be greater than 0.";

        using var connection = Database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {

            int quantity;

            using (var command = new NpgsqlCommand(
                "SELECT quantity FROM products WHERE id = @id FOR UPDATE",
                connection, transaction))
            {
                command.Parameters.AddWithValue("id", productId);

                var result = command.ExecuteScalar();

                if (result == null)
                {
                    transaction.Rollback();
                    return "Product not found.";
                }

                quantity = Convert.ToInt32(result);
            }

            
            if (qty > quantity)
            {
                transaction.Rollback();
                return $"Cannot sell: only {quantity} in stock.";
            }

            int newQuantity = quantity - qty;

           
            using (var command = new NpgsqlCommand(
                "UPDATE products SET quantity = @quantity WHERE id = @id",
                connection, transaction))
            {
                command.Parameters.AddWithValue("quantity", newQuantity);
                command.Parameters.AddWithValue("id", productId);
                command.ExecuteNonQuery();
            }

            
            using (var command = new NpgsqlCommand(
                "INSERT INTO stock_movements (product_id, change_qty) VALUES (@id, @qty)",
                connection, transaction))
            {
                command.Parameters.AddWithValue("id", productId);
                command.Parameters.AddWithValue("qty", -qty);
                command.ExecuteNonQuery();
            }

            transaction.Commit();

            return $"Sale registered. Remaining: {newQuantity}";
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public string Restock(int productId, int qty)
    {
        if (qty <= 0)
            return "Quantity must be greater than 0.";

        using var connection = Database.GetConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            int quantity;

            using (var command = new NpgsqlCommand(
                "SELECT quantity FROM products WHERE id = @id FOR UPDATE",
                connection, transaction))
            {
                command.Parameters.AddWithValue("id", productId);

                var result = command.ExecuteScalar();

                if (result == null)
                {
                    transaction.Rollback();
                    return "Product not found.";
                }

                quantity = Convert.ToInt32(result);
            }

            int newQuantity = quantity + qty;

            
            using (var command = new NpgsqlCommand(
                "UPDATE products SET quantity = @quantity WHERE id = @id",
                connection, transaction))
            {
                command.Parameters.AddWithValue("quantity", newQuantity);
                command.Parameters.AddWithValue("id", productId);
                command.ExecuteNonQuery();
            }

          
            using (var command = new NpgsqlCommand(
                "INSERT INTO stock_movements (product_id, change_qty) VALUES (@id, @qty)",
                connection, transaction))
            {
                command.Parameters.AddWithValue("id", productId);
                command.Parameters.AddWithValue("qty", qty);
                command.ExecuteNonQuery();
            }

            transaction.Commit();

            return $"Restocked. New quantity: {newQuantity}";
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
