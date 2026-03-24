using System;

namespace BusinessEntities
{
    public class Order : IdObject
    {
        public Guid ProductId { get; private set; }
        public string CustomerName { get; private set; }
        public int Quantity { get; private set; }
        public decimal TotalPrice { get; private set; }
        public string Status { get; private set; }
        public DateTime OrderDate { get; private set; }

        public void SetProductId(Guid productId) { ProductId = productId; }
        public void SetCustomerName(string name) { CustomerName = name; }
        public void SetQuantity(int qty) { Quantity = qty; }
        public void SetTotalPrice(decimal price) { TotalPrice = price; }
        public void SetStatus(string status) { Status = status; }
        public void SetOrderDate(DateTime date) { OrderDate = date; }
    }
}
