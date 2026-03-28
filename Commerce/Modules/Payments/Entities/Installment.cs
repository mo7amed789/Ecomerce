namespace Commerce.Modules.Payments.Entities
{
    public class Installment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public DateTime DueDate { get; set; }

        public bool IsPaid { get; set; }
    }
}
