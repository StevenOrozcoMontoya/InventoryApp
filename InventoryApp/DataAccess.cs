using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace InventoryApp
{
    public static class DataAccess
    {
        // 🔹 Aquí va tu connection string
        private static string connString = @"Server=DESKTOP-89VKBU8;Database=InventarioDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static List<Product> GetAll()
        {
            var list = new List<Product>();
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("SELECT Id, Name, Price, Category FROM Products ORDER BY Id", con))
            {
                con.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new Product
                        {
                            Id = rdr.GetInt32(0),
                            Name = rdr.GetString(1),
                            Price = rdr.GetDecimal(2),
                            Category = rdr.IsDBNull(3) ? "" : rdr.GetString(3)
                        });
                    }
                }
            }
            return list;
        }

        public static void Add(Product p)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("INSERT INTO Products (Name, Price, Category) VALUES (@name, @price, @category)", con))
            {
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@category", (object)p.Category ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void Update(Product p)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("UPDATE Products SET Name=@name, Price=@price, Category=@category WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@name", p.Name);
                cmd.Parameters.AddWithValue("@price", p.Price);
                cmd.Parameters.AddWithValue("@category", (object)p.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", p.Id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(int id)
        {
            using (var con = new SqlConnection(connString))
            using (var cmd = new SqlCommand("DELETE FROM Products WHERE Id=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
