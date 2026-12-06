using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Domain.Entities.Order;

namespace CakeSystem.Application.Services.Orders
{
    internal class OrdersService : IOrdersService
    {
        private readonly IOrdersRepository _ordersRepository;

        public async Task<string> CreateAsync(
            NewOrderDto order,
            string login,
            CancellationToken token)
                => await _ordersRepository.AddAsync(order, login, token);

        public async Task<bool> CheckClientAsync(
            string login,
            string orderId,
            CancellationToken token)
                => (await _ordersRepository.GetByIdAsync(orderId, token)).ClientLogin == login;

        public async Task<OrderHistoryRow> GetStatusAsync(
            string orderId,
            CancellationToken token)
                => await _ordersRepository.GetLastChangesAsync(orderId, token);

        public async Task<IEnumerable<Order>> GetOrdersAsync(
            Filters<Order> filters,
            CancellationToken token)
                => await _ordersRepository.GetOrdersAsync(filters, token);

        public async Task<bool> CheckAccoungManagerAsync(
            string login,
            string orderId, 
            CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> HasAccountManagerAsync(
            string orderId,
            CancellationToken token)
                => (await _ordersRepository.GetByIdAsync(orderId, token)).ManagerLogin != null;

        public async Task SetAccountManagerAsync(
            string orderId,
            string managerId,
            CancellationToken token)
        {
            throw new NotImplementedException();
        }

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;           
        }
    }
}
