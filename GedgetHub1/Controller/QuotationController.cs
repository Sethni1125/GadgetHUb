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
    public class QuotationController
    {
        public int SendQuotation(Quotation quotation)
        {
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = @"INSERT INTO Quotations (request_id, distributor_id, quoted_price, availability_status)
                         VALUES (@request_id, @distributor_id, @quoted_price, @availability_status)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@request_id", quotation.RequestId);
            cmd.Parameters.AddWithValue("@distributor_id", quotation.DistributorId);
            cmd.Parameters.AddWithValue("@quoted_price", quotation.QuotedPrice);
            cmd.Parameters.AddWithValue("@availability_status", quotation.AvailabilityStatus);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public List<Quotation> GetQuotationsByRequestId(int requestId)
        {
            List<Quotation> list = new List<Quotation>();
            SqlConnection con = DataaccessLayer.CreateConnection();
            string query = "SELECT * FROM Quotations WHERE request_id = @request_id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@request_id", requestId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Quotation
                {
                    QuotationId = Convert.ToInt32(row["quotation_id"]),
                    RequestId = Convert.ToInt32(row["request_id"]),
                    DistributorId = Convert.ToInt32(row["distributor_id"]),
                    QuotedPrice = Convert.ToDecimal(row["quoted_price"]),
                    AvailabilityStatus = row["availability_status"].ToString(),
                    QuotationDate = Convert.ToDateTime(row["quotation_date"])
                });
            }

            return list;
        }
    }
}