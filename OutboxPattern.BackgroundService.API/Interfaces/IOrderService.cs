using OutboxPattern.BackgrondService.API.Dtos;
using OutboxPattern.BackgrondService.API.Models;

namespace OutboxPattern.BackgrondService.API.Interfaces
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllOrders();
        Task<Guid> AddOrder(OrderCreateDto request);
    }
}
