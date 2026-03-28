namespace Commerce.Modules.Orders.DTOs
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }

        public List<OrderItemDto> Items { get; set; }

        public string PaymentType { get; set; }
    }

    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
