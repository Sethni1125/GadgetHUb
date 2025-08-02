using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GedgetHub1.Data
{
    public class DataaccessLayer
    {
       
        
            public static SqlConnection CreateConnection()
            {
                string connectionString = @"Data Source=LAPTOP-BFHBJAG4\SQLEXPRESS;Database=GadgethubDB;Trusted_Connection=True;";
                return new SqlConnection(connectionString);
            }
        

    }
}