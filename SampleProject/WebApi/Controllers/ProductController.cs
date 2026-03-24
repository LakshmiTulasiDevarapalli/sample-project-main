using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using BusinessEntities;
using Data.Repositories;
using WebApi.Models.Products;

namespace WebApi.Controllers
{
    [RoutePrefix("products")]
    public class ProductController : BaseApiController
    {
        [Route("{id:guid}/create")]
        [HttpPost]
        public HttpResponseMessage Create(Guid id, [FromBody] ProductModel model)
        {
            var p = new Product();
            p.SetId(id);
            p.SetName(model.Name);
            p.SetDescription(model.Description);
            p.SetPrice(model.Price);
            p.SetStock(model.Stock);
            InMemoryStore.Products[id] = p;
            return Found(p);
        }

        [Route("{id:guid}/update")]
        [HttpPost]
        public HttpResponseMessage Update(Guid id, [FromBody] ProductModel model)
        {
            if (!InMemoryStore.Products.ContainsKey(id))
                return DoesNotExist();
            var p = InMemoryStore.Products[id];
            p.SetName(model.Name);
            p.SetDescription(model.Description);
            p.SetPrice(model.Price);
            p.SetStock(model.Stock);
            return Found(p);
        }

        [Route("{id:guid}/delete")]
        [HttpDelete]
        public HttpResponseMessage Delete(Guid id)
        {
            if (!InMemoryStore.Products.ContainsKey(id))
                return DoesNotExist();
            InMemoryStore.Products.Remove(id);
            return Found();
        }

        [Route("{id:guid}")]
        [HttpGet]
        public HttpResponseMessage GetById(Guid id)
        {
            if (!InMemoryStore.Products.ContainsKey(id))
                return DoesNotExist();
            return Found(InMemoryStore.Products[id]);
        }

        [Route("list")]
        [HttpGet]
        public HttpResponseMessage GetList(string name = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var list = InMemoryStore.Products.Values
                .Where(p => name == null || p.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                .Where(p => minPrice == null || p.Price >= minPrice)
                .Where(p => maxPrice == null || p.Price <= maxPrice)
                .ToList();
            return Found(list);
        }
    }
}
