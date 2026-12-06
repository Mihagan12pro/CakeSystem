using CakeSystem.Application;
using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Application.Exceptions.InputSide;
using CakeSystem.Application.Services.Orders;
using CakeSystem.Domain.Entities;
using CakeSystem.Domain.Entities.Order;
using CakeSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CakeSystem.Infrastructure.PostgreSQL.Repositories
{
    internal class OrdersRepository : IOrdersRepository
    {
        private readonly AppDbContext _dbContext;

        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public async Task<string> AddAsync(
            NewOrderDto orderDto, 
            string login, 
            CancellationToken token)
        {
            User user = await _dbContext.Users.FirstAsync(
                u => u.Login == login, 
                token
            );

            StringBuilder id = new StringBuilder();

            DateTime dateTime = DateTime.UtcNow;
            
            DateOnly now = new DateOnly(
                dateTime.Year, 
                dateTime.Month,
                dateTime.Day
            );

            id.Append(now.Day);
            id.Append(now.Month);
            id.Append(now.Year);

            if (user.FullName != null)
            {
                string[] fullName = user.FullName.Split(' ');

                id.Append(char.ToUpper(fullName[0][0]));

                if (fullName.Length > 1)
                    id.Append(char.ToUpper(fullName[1][0]));
                else
                    id.Append('_');
            }
            else
                id.Append("__");

            id.Append(
                await _dbContext.Orders.CountAsync(o => o.StartDate == now) + 1
            );

            Order order = new Order
            {
                Id = id.ToString(),

                Description = orderDto.Description,

                ClientLogin = login,

                StartDate = now,

                Status = OrderStatus.New
            };

            await _dbContext.Orders.AddAsync(order, token);
            await _dbContext.SaveChangesAsync(token);

            await ModifyStatusAsync(
                order.Id, 
                order.Status,
                string.Empty,
                token
            );

            return order.Id;
        }

        public async Task<Order> GetByIdAsync(
            string id,
            CancellationToken token)
                => await _dbContext.Orders.FirstAsync(o => o.Id == id, token);

        public async Task<OrderHistoryRow> GetLastChangesAsync(
            string orderId,
            CancellationToken token)
                => await _dbContext.OrdersStatusHistory
                    .Where(oh => oh.OrderId == orderId)         
                    .OrderByDescending(oh => oh.ChangedAt)
                    .FirstAsync(token);


        public async Task<IEnumerable<Order>> GetOrdersAsync(
            Filters<Order> filters,
            CancellationToken token)
        {
            IQueryable<Order> orders = _dbContext.Orders;
            foreach (var filter in filters)
                orders = orders.Where(filter);

            return orders;
        }

        public async Task SetAccountManagerAsync(
            string orderId, 
            string managerLogin, 
            CancellationToken token)
        {
            try
            {
                await _semaphore.WaitAsync(token);

                var order = await _dbContext.Orders.FirstAsync(
                    o => o.Id == orderId,
                    token);

                if (order.ManagerLogin != null)
                    throw new ConflictException("This order already has a manager!");

                order.ManagerLogin = managerLogin;
                order.Status = OrderStatus.Accepted;

                OrderHistoryRow historyRow = new OrderHistoryRow
                {
                    ChangedAt = DateTime.UtcNow,

                    Status = order.Status,

                    OrderId = order.Id
                };

                await _dbContext.OrdersStatusHistory.AddAsync(historyRow, token);

                await _dbContext.SaveChangesAsync(token);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task ModifyStatusAsync(
            string orderId, 
            OrderStatus orderStatus,
            string comment,
            CancellationToken token)
        {
            try
            {
                await _semaphore.WaitAsync(token);

                var order = await _dbContext.Orders.FirstAsync(
                    o => o.Id == orderId,
                    token);

                order.Status = orderStatus;

                OrderHistoryRow historyRow = new OrderHistoryRow
                {
                    ChangedAt = DateTime.UtcNow,

                    Status = order.Status,

                    OrderId = order.Id,

                    Comment = comment
                };

                await _dbContext.OrdersStatusHistory.AddAsync(historyRow, token);

                await _dbContext.SaveChangesAsync(token);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task PatchPriceAsync(
            string orderId,
            decimal price,
            CancellationToken token)
        {
            var order = await _dbContext.Orders.FirstAsync(
                    o => o.Id == orderId,
                    token);

            order.Price = price;

            await _dbContext.SaveChangesAsync(token);
        }

        public async Task PatchEndDateAsync(
            string orderId,
            DateTime endDate,
            CancellationToken token)
        {
            var order = await _dbContext.Orders.FirstAsync(
                    o => o.Id == orderId,
                    token);

            order.EndDate = new DateOnly(endDate.Year, endDate.Month, endDate.Day);

            await _dbContext.SaveChangesAsync(token);
        }

        public OrdersRepository(AppDbContext dbContext)
            => _dbContext = dbContext;
    }
}
