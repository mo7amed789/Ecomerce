using Commerce.Data;

namespace Commerce.Modules.Orders.Services
{
    public class InventoryService
    {
        private readonly AppDbContext _db;

        public InventoryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> CheckStock(List<(int productId, int qty)> items)
        {
            foreach (var item in items)
            {
                var product = await _db.Products.FindAsync(item.productId);

                if (product == null || product.StockQuantity < item.qty)
                    return false;
            }

            return true;
        }

        public async Task ReserveStock(List<(int productId, int qty)> items)
        {
            foreach (var item in items)
            {
                var product = await _db.Products.FindAsync(item.productId);

                product.StockQuantity -= item.qty;
            }

            await _db.SaveChangesAsync();
        }

        public async Task ReturnStock(int productId, int qty)
        {
            var product = await _db.Products.FindAsync(productId);

            product.StockQuantity += qty;

            await _db.SaveChangesAsync();
        }

        public async Task<decimal> GetPrice(int productId)
        {
            var product = await _db.Products.FindAsync(productId);

            return product.Price;
        }
    }
}
