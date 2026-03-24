using System;

namespace BusinessEntities
{
    public class Product : IdObject
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        public void SetName(string name) { Name = name; }
        public void SetDescription(string desc) { Description = desc; }
        public void SetPrice(decimal price) { Price = price; }
        public void SetStock(int stock) { Stock = stock; }
    }
}
