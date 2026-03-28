namespace Commerce.Modules.Payments.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int? OrderId { get; set; }

        public decimal Amount { get; set; }

        public string Method { get; set; } // Cash / Installment

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
