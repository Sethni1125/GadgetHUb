using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GedgetHub1.Model
{
    public class Quotation
    {
        public int QuotationId { get; set; }
        public int RequestId { get; set; }
        public int DistributorId { get; set; }
        public decimal QuotedPrice { get; set; }
        public string AvailabilityStatus { get; set; }
        public DateTime QuotationDate { get; set; }

        public QuotationRequest QuotationRequest { get; set; }
        public Distributor Distributor { get; set; }
    }
}