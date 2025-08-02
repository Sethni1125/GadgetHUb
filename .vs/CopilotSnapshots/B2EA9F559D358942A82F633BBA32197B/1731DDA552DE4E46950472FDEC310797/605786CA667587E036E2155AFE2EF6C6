using GedgetHub1.Controller;
using GedgetHub1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace GedgetHub1
{
    /// <summary>
    /// Summary description for Gadgethubservise
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class Gadgethubservise : System.Web.Services.WebService
    {
        CustomerController customerController = new CustomerController();
        AdminLoginController adminController = new AdminLoginController();
        CartController cartController = new CartController();
        OrderController orderController = new OrderController();
        DistributorController distributorController = new DistributorController();
        QuotationController quotationController = new QuotationController();

        // --- Admin ---
        [WebMethod]
        public bool AdminLogin(string email, string password)
        {
            return adminController.Login(email, password);
        }

        // --- Customer ---
        [WebMethod]
        public int RegisterCustomer(Customer customer)
        {
            return customerController.RegisterCustomer(customer);
        }

        [WebMethod]
        public bool CustomerLogin(string email, string password)
        {
            return customerController.Login(email, password);
        }

        // --- Cart ---
        [WebMethod]
        public int AddToCart(CartItem cartItem)
        {
            return cartController.AddToCart(cartItem);
        }

        [WebMethod]
        public List<CartItem> GetCartByCustomer(int customerId)
        {
            return cartController.GetCartByCustomer(customerId);
        }

        // --- Order ---
        [WebMethod]
        public int PlaceOrder(Order order, List<OrderItem> items)
        {
            return orderController.PlaceOrder(order, items);
        }

        // --- Distributor ---
        [WebMethod]
        public bool DistributorLogin(string email, string password)
        {
            return distributorController.Login(email, password);
        }

        [WebMethod]
        public int AddOrUpdateProduct(Product product)
        {
            return distributorController.AddOrUpdateProduct(product);
        }

        // --- Quotation ---
        [WebMethod]
        public int SendQuotation(Quotation quotation)
        {
            return quotationController.SendQuotation(quotation);
        }

        [WebMethod]
        public List<Quotation> GetQuotationsByRequestId(int requestId)
        {
            return quotationController.GetQuotationsByRequestId(requestId);
        }
    }
}
