namespace EstoqueApi.DTOs
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<OrderItemCreateDto> Items { get; set; }
    }
}
