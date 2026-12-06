using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Domain.Entities.Order;
using CakeSystem.Domain.Enums;

namespace CakeSystem.Application.Services.Orders
{
    public interface IOrdersRepository
    {
        Task<string> AddAsync(
            NewOrderDto orderDto, 
            string login, 
            CancellationToken token);

        Task<Order> GetByIdAsync(
            string id,
            CancellationToken token);

        Task<IEnumerable<Order>> GetOrdersAsync(
            Filters<Order> filters,
            CancellationToken token);

        Task<OrderHistoryRow> GetLastChangesAsync(
            string id,
            CancellationToken token);

        Task ModifyStatusAsync(
            string orderId,
            OrderStatus orderStatus, 
            string comment,
            CancellationToken token);

        Task SetAccountManagerAsync(
            string orderId, 
            string managerId, 
            CancellationToken token);

        Task PatchPriceAsync(
            string orderId,
            decimal price,
            CancellationToken token);

        Task PatchEndDateAsync(
            string orderId,
            DateTime endDate,
            CancellationToken token);
    }
}
