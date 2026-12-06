using Mapster;
using Microsoft.EntityFrameworkCore;
using OutboxPattern.BackgrondService.API.Context;
using OutboxPattern.BackgrondService.API.Dtos;
using OutboxPattern.BackgrondService.API.Interfaces;
using OutboxPattern.BackgrondService.API.Models;

namespace OutboxPattern.BackgrondService.API.Services
{
    public class OrderService : IOrderService
    {
        public ApplicationDbContext _context { get; }
        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllOrders()
        {
            var orders = await _context.GetOrders.ToListAsync();

            return orders;
        }

        public async Task<Guid> AddOrder(OrderCreateDto request)
        {
            var order = request.Adapt<Order>();
            order.CreatedDate = DateTimeOffset.Now;

            _context.Add(order);
            await _context.SaveChangesAsync();

            return order.Id;
        }
    }
}
