using Commerce.Data;

namespace Commerce.Modules.Orders.Services
{
    public class CustomerService
    {
        private readonly AppDbContext _db;

        public CustomerService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CanPlaceOrder(int customerId, decimal orderAmount)
        {
            var customer = await _db.Customers.FindAsync(customerId);

            if (customer == null) throw new Exception("Customer not found");

            return (customer.CurrentDebt + orderAmount) <= customer.CreditLimit;
        }

        public async Task AddDebt(int customerId, decimal amount)
        {
            var customer = await _db.Customers.FindAsync(customerId);

            customer.CurrentDebt += amount;

            await _db.SaveChangesAsync();
        }

        public async Task ReduceDebt(int customerId, decimal amount)
        {
            var customer = await _db.Customers.FindAsync(customerId);

            customer.CurrentDebt -= amount;

            await _db.SaveChangesAsync();
        }
    }
}
