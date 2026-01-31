using System.Collections.Generic;
using System.Data.SQLite;
using LaptopShopManagement.Models;

namespace LaptopShopManagement.Data
{
    public class LaptopRepository
    {
        public void AddLaptop(Laptop laptop)
        {
            using var con = DBUtility.GetConnection();
            con.Open();

            string query = @"INSERT INTO Laptops
                            (Brand, Model, Price, Stock)
                            VALUES (@Brand, @Model, @Price, @Stock)";

            using var cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@Brand", laptop.Brand);
            cmd.Parameters.AddWithValue("@Model", laptop.Model);
            cmd.Parameters.AddWithValue("@Price", laptop.Price);
            cmd.Parameters.AddWithValue("@Stock", laptop.Stock);

            cmd.ExecuteNonQuery();
        }

        public void DeleteLaptop(int id)
        {
            using var con = DBUtility.GetConnection();
            con.Open();

            string query = "DELETE FROM Laptops WHERE Id = @Id";
            using var cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }

        public List<Laptop> SearchLaptops(string keyword)
        {
            List<Laptop> laptops = new List<Laptop>();

            using var con = DBUtility.GetConnection();
            con.Open();

            string query = @"SELECT * FROM Laptops
                            WHERE Brand LIKE @key OR Model LIKE @key";

            using var cmd = new SQLiteCommand(query, con);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                laptops.Add(new Laptop
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Brand = reader["Brand"].ToString(),
                    Model = reader["Model"].ToString(),
                    Price = Convert.ToDouble(reader["Price"]),
                    Stock = Convert.ToInt32(reader["Stock"])
                });
            }

            return laptops;
        }

        public List<Laptop> GetAllLaptops()
        {
            List<Laptop> laptops = new List<Laptop>();

            using var con = DBUtility.GetConnection();
            con.Open();

            using var cmd = new SQLiteCommand("SELECT * FROM Laptops", con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                laptops.Add(new Laptop
                {
                    Id = reader.GetInt32(0),
                    Brand = reader.GetString(1),
                    Model = reader.GetString(2),
                    Price = reader.GetDouble(3),
                    Stock = reader.GetInt32(4)
                });
            }

            return laptops;
        }
    }
}
