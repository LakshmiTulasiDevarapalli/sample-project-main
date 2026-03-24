using System;
using System.Collections.Generic;
using BusinessEntities;

namespace Data.Repositories
{
    public static class InMemoryStore
    {
        public static Dictionary<Guid, Product> Products = new Dictionary<Guid, Product>();
        public static Dictionary<Guid, Order> Orders = new Dictionary<Guid, Order>();
    }
}
