using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GedgetHub1.Model
{
    public class QuotationRequest
    {
        public int RequestId { get; set; }
        public int CustomerId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public DateTime RequestDate { get; set; }

        public Customer Customer { get; set; }
    }
}