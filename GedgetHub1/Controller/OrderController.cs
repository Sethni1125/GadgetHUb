using GedgetHub1.Data;
using GedgetHub1.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Controller
{
    public class OrderController
    {
        public int PlaceOrder(Order order, List<OrderItem> items)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            con.Open();
            SqlTransaction transaction = con.BeginTransaction();

            try
            {
                string insertOrderQuery = @"INSERT INTO Orders (customer_id, total_amount)
                                        OUTPUT INSERTED.order_id
                                        VALUES (@customer_id, @total_amount)";
                SqlCommand orderCmd = new SqlCommand(insertOrderQuery, con, transaction);
                orderCmd.Parameters.AddWithValue("@customer_id", order.CustomerId);
                orderCmd.Parameters.AddWithValue("@total_amount", order.TotalAmount);
                int orderId = (int)orderCmd.ExecuteScalar();

                foreach (var item in items)
                {
                    string itemQuery = @"INSERT INTO Order_Items (order_id, product_id, quantity, price)
                                     VALUES (@order_id, @product_id, @quantity, @price)";
                    SqlCommand itemCmd = new SqlCommand(itemQuery, con, transaction);
                    itemCmd.Parameters.AddWithValue("@order_id", orderId);
                    itemCmd.Parameters.AddWithValue("@product_id", item.ProductId);
                    itemCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    itemCmd.Parameters.AddWithValue("@price", item.Price);
                    itemCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                return 0;
            }
            finally
            {
                con.Close();
            }
        }
    }
}