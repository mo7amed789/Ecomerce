using Commerce.Data;
using Commerce.Modules.Orders.Services;
using Commerce.Modules.Payments.Entities;

namespace Commerce.Modules.Payments.Services
{
    public class PaymentService
    {
        private readonly AppDbContext _db;
        private readonly CustomerService _customerService;

        public PaymentService(AppDbContext db, CustomerService customerService)
        {
            _db = db;
            _customerService = customerService;
        }

        public async Task RecordPayment(int customerId, decimal amount)
        {
            var payment = new Payment
            {
                CustomerId = customerId,
                Amount = amount,
                Method = "Cash"
            };

            _db.Payments.Add(payment);

            // 🔥 تقليل الدين
            await _customerService.ReduceDebt(customerId, amount);

            await _db.SaveChangesAsync();
        }

        public async Task CreateInstallments(int orderId, decimal total, int months)
        {
            var monthly = total / months;

            for (int i = 1; i <= months; i++)
            {
                _db.Installments.Add(new Installment
                {
                    OrderId = orderId,
                    Amount = monthly,
                    DueDate = DateTime.UtcNow.AddMonths(i),
                    IsPaid = false
                });
            }

            await _db.SaveChangesAsync();
        }
    }
}
