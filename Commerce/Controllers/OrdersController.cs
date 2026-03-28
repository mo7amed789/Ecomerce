using Commerce.Modules.Orders.DTOs;
using Commerce.Modules.Orders.Services;
using Commerce.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Commerce.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize] // 🔐 حماية كاملة
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _service;

        public OrdersController(OrderService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            var order = await _service.CreateOrderAsync(dto);
            return Ok(ApiResponse<object>.Ok(order, "Order created"));
        }

        [HttpPost("{id}/approve")]
        [Authorize(Roles = "Admin")] // 🔥 مهم
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _service.ApproveOrderAsync(id);
            return Ok(result);
        }

        [HttpPost("{id}/deliver")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deliver(int id)
        {
            var result = await _service.MarkDeliveredAsync(id);
            return Ok(result);
        }
    }
}