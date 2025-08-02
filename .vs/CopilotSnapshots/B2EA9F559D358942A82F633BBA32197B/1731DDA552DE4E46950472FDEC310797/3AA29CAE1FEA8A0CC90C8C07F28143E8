using GedgetHub1.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Controller
{
    public class AdminLoginController
    {
        public bool Login(string email, string password)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = "SELECT COUNT(*) FROM Admins WHERE Email = @Email AND Password = @Password";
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