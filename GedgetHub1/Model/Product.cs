using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GedgetHub1.Model
{
    public class Product
    {
        public int ProductId { get; set; }
        public int DistributorId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public Distributor Distributor { get; set; }
    }
}