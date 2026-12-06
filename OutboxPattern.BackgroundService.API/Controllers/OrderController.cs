using Microsoft.AspNetCore.Mvc;
using OutboxPattern.BackgrondService.API.Dtos;
using OutboxPattern.BackgrondService.API.Interfaces;
using OutboxPattern.BackgrondService.API.Services;

namespace OutboxPattern.BackgrondService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
           _orderService = orderService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetOrders()
        {
            var orderList = await _orderService.GetAllOrders();

            return Ok(orderList);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddOrder([FromBody] OrderCreateDto request)
        {

            var orderResult = await _orderService.AddOrder(request);

            return Ok(orderResult);
        }
    }
}
