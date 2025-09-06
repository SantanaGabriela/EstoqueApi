namespace EstoqueApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } 
        public decimal Total { get; set; }
        public string Status { get; set; } 
        public DateTime OrderDate { get; set; } 

        public ICollection<OrderItem> Items { get; set; } 
    }
}
