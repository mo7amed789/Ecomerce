using Commerce.Data;
using Commerce.Modules.Orders.Services;

namespace Commerce.Modules.Returns.Services
{
    public class ReturnService
    {
        private readonly AppDbContext _db;
        private readonly InventoryService _inventory;
        private readonly CustomerService _customer;

        public ReturnService(
            AppDbContext db,
            InventoryService inventory,
            CustomerService customer)
        {
            _db = db;
            _inventory = inventory;
            _customer = customer;
        }

        public async Task ApproveReturn(int returnId)
        {
            var ret = await _db.Returns.FindAsync(returnId);

            var items = _db.ReturnItems
                .Where(x => x.ReturnId == returnId)
                .ToList();

            decimal totalRefund = 0;

            foreach (var item in items)
            {
                await _inventory.ReturnStock(item.ProductId, item.Quantity);
                totalRefund += item.RefundAmount;
            }

            // 🔥 تقليل الدين
            await _customer.ReduceDebt(ret.CustomerId, totalRefund);

            ret.Status = "Approved";

            await _db.SaveChangesAsync();
        }
    }
}
