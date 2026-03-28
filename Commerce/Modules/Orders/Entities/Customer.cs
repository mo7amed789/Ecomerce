namespace Commerce.Modules.Orders.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Phone { get; set; }

        public decimal CreditLimit { get; set; }

        public decimal CurrentDebt { get; set; }
    }
}
