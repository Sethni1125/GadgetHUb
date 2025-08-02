using GedgetHub1.Data;
using GedgetHub1.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Controller
{
    public class CartController
    {
       

        public int AddToCart(CartItem cart)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = @"INSERT INTO Cart (customer_id, product_id, quantity) 
                         VALUES (@customer_id, @product_id, @quantity)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@customer_id", cart.CustomerID);
            cmd.Parameters.AddWithValue("@product_id", cart.ProductID);
            cmd.Parameters.AddWithValue("@quantity", cart.Quantity);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public List<CartItem> GetCartByCustomer(int customerId)
        {
            List<CartItem> cart = new List<CartItem>();
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = @"SELECT * FROM Cart WHERE customer_id = @customer_id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@customer_id", customerId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                cart.Add(new CartItem
                {
                    CartID = Convert.ToInt32(row["cart_id"]),
                    CustomerID = Convert.ToInt32(row["customer_id"]),
                    ProductID = Convert.ToInt32(row["product_id"]),
                    Quantity = Convert.ToInt32(row["quantity"])
                });
            }

            return cart;
        }
    }
}