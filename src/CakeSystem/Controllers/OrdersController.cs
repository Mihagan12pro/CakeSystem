using CakeSystem.Application;
using CakeSystem.Application.DTOs.Orders;
using CakeSystem.Application.Services.Orders;
using CakeSystem.Application.Utils;
using CakeSystem.Domain.Entities.Order;
using CakeSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace CakeSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
       [HttpPost()]
       [Authorize(Roles = "Client")]
        public async Task<IActionResult> MakeOrder(
           [FromBody] NewOrderDto order,
           [FromServices] IOrdersService ordersService,
           CancellationToken token)
       {
            string login = User.FindFirstValue("sub");
            var id = await ordersService.CreateAsync(
                order, 
                login, 
                token
            );

            string uriSubPath = UriWizard.EncodePartOfUri($"/api/orders/{id}");

            return Created(UriWizard.CreateUri(Request, uriSubPath), id);
       }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> CheckOrderHistory(
            [FromRoute] string id,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            Roles role = (Roles)Enum.Parse(
                typeof(Roles),
                User.FindFirstValue("role")
            );

            if (role == Roles.Client)
            {
                if (!await ordersService.CheckClientAsync(User.FindFirstValue("sub"), id, token))
                    return StatusCode(StatusCodes.Status403Forbidden); 
            }

            return Ok(await ordersService.GetStatusAsync(id, token));
        }

        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAll(
            [FromQuery] OrderStatus? status,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            var filters = new Filters<Order>();

            Roles role = (Roles)Enum.Parse(
                typeof(Roles),
                User.FindFirstValue("role")
            );

            string login = User.FindFirstValue("sub");

            if (role == Roles.Client)
            {
                filters.Add(o => o.ClientLogin == login);
            }
            else if (role == Roles.AccountManager)
            {
                filters.Add(o => o.ManagerLogin == login || o.ManagerLogin == null);
            }

            if (status != null)
                filters.Add(o => o.Status == status);

            var orders = await ordersService.GetOrdersAsync(filters, token);

            return Ok(orders.Select(o => new GetOrderDto(o.Id, o.Description)));
        }

        [HttpPatch("{orderId}/accept")]
        [Authorize(Roles = "AccountManager")]
        public async Task<IActionResult> AcceptOrder(
            [FromRoute] string orderId,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            if (await ordersService.HasAccountManagerAsync(orderId, token))
                return Forbid("This order already has a manager!");

            string managerLogin = User.FindFirstValue("sub");

            await ordersService.SetAccountManagerAsync(
                orderId,
                managerLogin,
                token);

            return Ok();
        }

        [HttpPatch("{orderId}/reject")]
        [Authorize(Roles = "AccountManager")]
        public async Task<IActionResult> RejectOrder(
            [FromRoute] string orderId,
            [FromBody, Required] string comment,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            await ordersService.RejectAsync(
                orderId,
                User.FindFirstValue("sub"),
                comment,
                token);

            return Ok();
        }

        [HttpPatch("{orderId}/cancel")]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> CancelOrder(
            [FromRoute] string orderId,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            await ordersService.CancelAsync(
                orderId,
                User.FindFirstValue("sub"),
                token);

            return Ok();
        }

        [HttpPut("{orderId}/modify")]
        [Authorize(Roles = "AccountManager")]
        public async Task<IActionResult> PutOrder(
            [FromRoute] string orderId,
            [FromBody]  decimal? price,
            [FromBody] DateTime? endAt,
            [FromServices] IOrdersService ordersService,
            CancellationToken token)
        {
            string managerLogin = User.FindFirstValue("sub");

            await ordersService.PutAsync(
                orderId, 
                managerLogin,
                price,
                endAt,
                token
            ); 

            return Ok();
        }
    }
}
