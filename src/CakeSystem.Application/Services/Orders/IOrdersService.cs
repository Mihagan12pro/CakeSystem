using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Domain.Entities.Order;

namespace CakeSystem.Application.Services.Orders
{
    public interface IOrdersService
    {
        Task<string> CreateAsync(
            NewOrderDto order,
            string login,
            CancellationToken token);

        Task<bool> CheckClientAsync(
            string login,
            string orderId,
            CancellationToken token);

        Task<bool> HasAccountManagerAsync(
            string orderId,
            CancellationToken token);

        Task<Order> GetOrderAsync(
            string orderId,
            CancellationToken token);

        Task<IEnumerable<Order>> GetOrdersAsync(
            Filters<Order> filters,
            CancellationToken token);

        Task<OrderHistoryRow> GetStatusAsync(
            string orderId, 
            CancellationToken token);

        Task SetAccountManagerAsync(
            string orderId,
            string managerId,
            CancellationToken token);

        Task RejectAsync(
            string orderId,
            string managerId,
            string reason,
            CancellationToken token);

        Task CancelAsync(
            string orderId,
            string userId, 
            CancellationToken token);

        Task PutAsync(
            string orderId,
            string managerLogin,
            decimal? price,
            DateTime? endAt,
            CancellationToken token);
    }
}
