using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductMicroServices.Model;

namespace ProductMicroServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public List<Product> _products = new List<Product>()
        {
            new Product{Id=1,Name="Pen",price=10},
            new Product{Id=2,Name="Pencil",price=5 }
        };
        [HttpGet]
        public IEnumerable<Product> GetAll()
        {
            return _products.ToList(); 
        }
        [HttpGet("{id}")]
        public Product GetById(int id)
        {
            return _products.Find(x=>x.Id==id);
        }
    }
}
