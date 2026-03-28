using Commerce.Shared.Enums;

namespace Commerce.Modules.Orders.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Submitted;

        public PaymentType PaymentType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? DriverId { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
