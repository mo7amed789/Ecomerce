namespace Commerce.Modules.Returns.Entity
{
    public class ReturnItem
    {
        public int Id { get; set; }

        public int ReturnId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal RefundAmount { get; set; }
    }
}
