

using Npgsql;


namespace MiniShop.Services
{
    public class ReportService
    {
        
        public void ProductsWithCategory()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT products.name, products.price, products.quantity, categories.name AS category " +
                         "FROM products " +
                         "LEFT JOIN categories ON products.category_id = categories.id";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("\nProducts with category:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["name"] + " — " +
                    reader["price"] + " — " +
                    reader["quantity"] + " — " +
                    reader["category"]
                );
            }
        }

        public void LowStock()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            Console.Write("Enter quantity limit: ");
            int limit = Convert.ToInt32(Console.ReadLine());

            string sql = "SELECT * FROM products WHERE quantity < @limit";

            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("limit", limit);

            using var reader = command.ExecuteReader();

            Console.WriteLine("\nLow stock:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["name"] + " — " +
                    reader["quantity"]
                );
            }
        }

      
        public void CategorySummary()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT categories.name, " +
                         "COUNT(products.id) AS product_count, " +
                         "COALESCE(SUM(products.quantity * products.price), 0) AS stock_value " +
                         "FROM categories " +
                         "LEFT JOIN products ON categories.id = products.category_id " +
                         "GROUP BY categories.id, categories.name";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("\nCategory summary:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["name"] + " — " +
                    reader["product_count"] + " product(s) — " +
                    "stock value: " + Convert.ToDecimal(reader["stock_value"]).ToString("F2")
                );
            }
        }


        public void SalesPerProduct()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string sql = "SELECT products.name, " +
                         "COALESCE(SUM(CASE WHEN stock_movements.change_qty < 0 " +
                         "THEN -stock_movements.change_qty ELSE 0 END), 0) AS total_sold " +
                         "FROM products " +
                         "LEFT JOIN stock_movements ON products.id = stock_movements.product_id " +
                         "GROUP BY products.id, products.name " +
                         "ORDER BY total_sold DESC";

            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();

            Console.WriteLine("\nSales per product:");

            while (reader.Read())
            {
                Console.WriteLine(
                    reader["name"] + " — sold: " +
                    reader["total_sold"]
                );
            }
        }
    }
}
