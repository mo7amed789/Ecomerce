namespace Commerce.Modules.Returns.Entity
{
    public class Return
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public string Status { get; set; } // Requested / Approved

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
