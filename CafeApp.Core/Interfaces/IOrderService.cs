using CafeApp.Core.DTOs;
using CafeApp.Core.Models;

namespace CafeApp.Core.Interfaces;

public interface IOrderService
{
    Task<Order> PlaceOrderAsync(AddOrderDto orderDto, CancellationToken cancellationToken);
}
