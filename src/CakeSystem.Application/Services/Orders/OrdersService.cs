using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Application.Exceptions.InputSide;
using CakeSystem.Domain.Entities.Order;
using CakeSystem.Domain.Enums;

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

        public async Task<bool> HasAccountManagerAsync(
            string orderId,
            CancellationToken token)
                => (await _ordersRepository.GetByIdAsync(orderId, token)).ManagerLogin != null;

        public async Task SetAccountManagerAsync(
            string orderId,
            string managerId,
            CancellationToken token)
        {
            Order order = await _ordersRepository.GetByIdAsync(orderId, token);
            if (order.Status != Domain.Enums.OrderStatus.New)
                throw new ConflictException("Only orders with the status \"new\" are accepted!");


            await _ordersRepository.SetAccountManagerAsync(orderId, managerId, token);
        }

        public async Task RejectAsync(
            string orderId, 
            string managerId, 
            string reason,
            CancellationToken token)
        {
            var order = await _ordersRepository.GetByIdAsync(orderId, token);
            if (order.ManagerLogin == null)
                throw new BadInputException("This order does not have a manager!");
            else if (order.ManagerLogin != managerId)
                throw new ForbidException("This user has no rights for rejecting this order!");
            else if (order.Status == OrderStatus.Done || order.Status == OrderStatus.Cancelled)
                throw new ConflictException("Too late for rejecting this order!");
            else if (order.Status == OrderStatus.Rejected)
                throw new ConflictException("This order had been already rejected!");

            await _ordersRepository.ModifyStatusAsync(
                orderId, 
                OrderStatus.Rejected,
                reason,
                token);
        }

        public async Task<Order> GetOrderAsync(
            string orderId,
            CancellationToken token)
                => await _ordersRepository.GetByIdAsync(orderId, token);

        public OrdersService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;           
        }
    }
}
