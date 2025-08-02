using GedgetHub1.Data;
using GedgetHub1.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Controller
{
    public class CustomerController
    {
        public int RegisterCustomer(Customer customer)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = @"INSERT INTO Customers (name, email, password, phone, address) 
                         VALUES (@name, @email, @password, @phone, @address)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@password", customer.Password);
            cmd.Parameters.AddWithValue("@phone", customer.Phone);
            cmd.Parameters.AddWithValue("@address", customer.Address);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public bool Login(string email, string password)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = "SELECT COUNT(*) FROM Customers WHERE Email = @Email AND Password = @Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            con.Open();
            int result = (int)cmd.ExecuteScalar();
            con.Close();
            return result > 0;
        }
    }
}