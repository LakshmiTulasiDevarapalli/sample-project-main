using System;

namespace WebApi.Models.Orders
{
    public class OrderModel
    {
        public Guid ProductId { get; set; }
        public string CustomerName { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public DateTime OrderDate { get; set; }
    }
}
