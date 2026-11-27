
using System.Data;
using Npgsql;


namespace MiniShop.Services
{
    public class DataSetService
    {
        public void IncreasePrices()
        {
            using var connection = Database.GetConnection();
            connection.Open();

            
            string sql = "SELECT * FROM products";

            NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sql, connection);

            NpgsqlCommandBuilder builder = new NpgsqlCommandBuilder(adapter);

            DataSet ds = new DataSet();

            adapter.Fill(ds, "products");

            Console.Write("Enter category ID: ");
            int categoryId = Convert.ToInt32(Console.ReadLine());

            // 3. Изменяем цены
            DataTable table = ds.Tables["products"];

            foreach (DataRow row in table.Rows)
            {
                if (Convert.ToInt32(row["category_id"]) == categoryId)
                {
                    decimal price = Convert.ToDecimal(row["price"]);

                    price = Math.Round(price * 1.10m, 2);

                    row["price"] = price;
                }
            }

            
            int count = 0;

            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Modified)
                {
                    count++;
                }
            }

            Console.WriteLine("Modified rows: " + count);

        
            adapter.Update(ds, "products");

            Console.WriteLine("Changes saved!");

            
            DataSet newDs = new DataSet();

            adapter.Fill(newDs, "products");

            Console.WriteLine("\nNew prices:");

            foreach (DataRow row in newDs.Tables["products"].Rows)
            {
                Console.WriteLine(
                    row["name"] + " — " + row["price"]
                );
            }
        }
    }
}
