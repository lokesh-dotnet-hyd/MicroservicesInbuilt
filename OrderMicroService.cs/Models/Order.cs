namespace OrderMicroService.cs.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }
    }
}
