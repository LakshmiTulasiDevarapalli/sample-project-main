using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using BusinessEntities;
using Data.Repositories;
using WebApi.Models.Orders;

namespace WebApi.Controllers
{
    [RoutePrefix("orders")]
    public class OrderController : BaseApiController
    {
        [Route("{id:guid}/create")]
        [HttpPost]
        public HttpResponseMessage Create(Guid id, [FromBody] OrderModel model)
        {
            var o = new Order();
            o.SetId(id);
            o.SetProductId(model.ProductId);
            o.SetCustomerName(model.CustomerName);
            o.SetQuantity(model.Quantity);
            o.SetTotalPrice(model.TotalPrice);
            o.SetStatus(model.Status);
            o.SetOrderDate(model.OrderDate == default ? DateTime.UtcNow : model.OrderDate);
            InMemoryStore.Orders[id] = o;
            return Found(o);
        }

        [Route("{id:guid}/update")]
        [HttpPost]
        public HttpResponseMessage Update(Guid id, [FromBody] OrderModel model)
        {
            if (!InMemoryStore.Orders.ContainsKey(id))
                return DoesNotExist();
            var o = InMemoryStore.Orders[id];
            o.SetProductId(model.ProductId);
            o.SetCustomerName(model.CustomerName);
            o.SetQuantity(model.Quantity);
            o.SetTotalPrice(model.TotalPrice);
            o.SetStatus(model.Status);
            o.SetOrderDate(model.OrderDate);
            return Found(o);
        }

        [Route("{id:guid}/delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(Guid id)
        {
            if (!InMemoryStore.Orders.ContainsKey(id))
                return DoesNotExist();
            InMemoryStore.Orders.Remove(id);
            return Found();
        }

        [Route("{id:guid}")]
        [HttpGet]
        public HttpResponseMessage GetById(Guid id)
        {
            if (!InMemoryStore.Orders.ContainsKey(id))
                return DoesNotExist();
            return Found(InMemoryStore.Orders[id]);
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetList(string customerName = null, string status = null, Guid? productId = null)
        {
            var list = InMemoryStore.Orders.Values
                .Where(o => customerName == null || o.CustomerName.IndexOf(customerName, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(o => status == null || string.Equals(o.Status, status, StringComparison.OrdinalIgnoreCase))
                .Where(o => productId == null || o.ProductId == productId)
                .ToList();
            return Found(list);
        }
    }
}
