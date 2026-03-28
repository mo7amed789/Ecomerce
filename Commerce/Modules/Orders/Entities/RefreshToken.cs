namespace Commerce.Modules.Orders.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }

        public string TokenHash { get; set; } = default!;   // ✅ بدل التخزين الخام
        public string UserId { get; set; } = default!;

        public string? DeviceId { get; set; }               // 📱 device binding
        public string? IpAddress { get; set; }

        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }

        public string? ReplacedByTokenHash { get; set; }    // 🔁 rotation chain
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
