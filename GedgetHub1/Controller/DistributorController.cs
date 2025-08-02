using GedgetHub1.Data;
using GedgetHub1.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Controller
{
    public class DistributorController
    {
        public bool Login(string email, string password)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = "SELECT COUNT(*) FROM Distributors WHERE Email = @Email AND Password = @Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            con.Open();
            int result = (int)cmd.ExecuteScalar();
            con.Close();
            return result > 0;
        }

        public int AddOrUpdateProduct(Product product)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = @"IF EXISTS (SELECT 1 FROM Products WHERE product_id = @product_id)
                         UPDATE Products SET product_name = @product_name, description = @description, price = @price, stock = @stock
                         WHERE product_id = @product_id
                         ELSE
                         INSERT INTO Products (distributor_id, product_name, description, price, stock)
                         VALUES (@distributor_id, @product_name, @description, @price, @stock)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@product_id", product.ProductId);
            cmd.Parameters.AddWithValue("@distributor_id", product.DistributorId);
            cmd.Parameters.AddWithValue("@product_name", product.ProductName);
            cmd.Parameters.AddWithValue("@description", product.Description);
            cmd.Parameters.AddWithValue("@price", product.Price);
            cmd.Parameters.AddWithValue("@stock", product.Stock);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }
    }
}