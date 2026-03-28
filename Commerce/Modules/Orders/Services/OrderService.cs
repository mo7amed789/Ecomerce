using Commerce.Data;
using Commerce.Modules.Orders.DTOs;
using Commerce.Modules.Orders.Entities;
using Commerce.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace Commerce.Modules.Orders.Services
{
    public class OrderService
    {
        private readonly AppDbContext _db;
        private readonly CustomerService _customerService;
        private readonly InventoryService _inventoryService;

        public OrderService(AppDbContext db, CustomerService customerService, InventoryService inventoryService)
        {
            _db = db;
            _customerService = customerService;
            _inventoryService = inventoryService;
        }

        public async Task<Order> CreateOrderAsync(CreateOrderDto dto)
        {
            var order = new Order
            {
                CustomerId = dto.CustomerId,
                PaymentType = Enum.Parse<PaymentType>(dto.PaymentType, true)
            };

            var itemsList = new List<(int productId, int qty)>();

            foreach (var item in dto.Items)
            {
                var price = await _inventoryService.GetPrice(item.ProductId);

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = price
                });

                itemsList.Add((item.ProductId, item.Quantity));
            }

            order.TotalAmount = order.Items.Sum(x => x.Total);

            // 🔥 Check Credit
            if (order.PaymentType != PaymentType.Cash)
            {
                var canPlace = await _customerService
                    .CanPlaceOrder(order.CustomerId, order.TotalAmount);

                if (!canPlace)
                    throw new Exception("Credit limit exceeded");
            }

            // 🔥 Check Stock
            var hasStock = await _inventoryService.CheckStock(itemsList);

            if (!hasStock)
                throw new Exception("Insufficient stock");

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return order;
        }

        public async Task<bool> ApproveOrderAsync(int orderId)
        {
            var order = await _db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return false;

            if (order.Status != OrderStatus.Submitted)
                throw new Exception("Invalid state");

            var items = order.Items
                .Select(x => (x.ProductId, x.Quantity))
                .ToList();

            // 🔥 Reserve Stock
            await _inventoryService.ReserveStock(items);

            // 🔥 Handle Credit
            if (order.PaymentType != PaymentType.Cash)
            {
                await _customerService.AddDebt(order.CustomerId, order.TotalAmount);
            }

            order.Status = OrderStatus.Approved;

            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> MarkDeliveredAsync(int orderId)
        {
            var order = await _db.Orders.FindAsync(orderId);

            if (order == null) return false;

            order.Status = OrderStatus.Delivered;

            await _db.SaveChangesAsync();

            return true;
        }
    }
}
