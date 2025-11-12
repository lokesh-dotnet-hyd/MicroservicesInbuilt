using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderMicroService.cs.Models;
using OrderMicroService.Model;

namespace OrderMicroService.cs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public static List<Order> orders = new List<Order>();
        [HttpGet]
        public IEnumerable<Order> GetAll()
        {
            return orders;
        }
        [HttpPost]
        public async Task<IActionResult> Add(OrderDto order)
        {
            // Create HttpClient
            var client = _httpClientFactory.CreateClient();

            // Call Product Microservice
            var response = await client.GetAsync($"http://localhost:5238/api/product/{order.ProductId}");
            if (!response.IsSuccessStatusCode)
                return BadRequest("Product not found");

            var product = await response.Content.ReadFromJsonAsync<Product>();
            Order o=new Order()
            {
                Id=orders.Count+1,
                ProductId = product.Id,

                quantity = order.quantity,
                price = order.quantity * product.price
            };
            
           

            // Add order to list
            orders.Add(o);

            return Ok(o);
        }




    }
}
