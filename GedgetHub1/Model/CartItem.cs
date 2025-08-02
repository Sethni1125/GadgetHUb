using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GedgetHub1.Model
{
    public class CartItem
    {
        public int CartID { get; set; }
        public int CustomerID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }

        // Optional: add navigation properties if needed
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
    }
    }
