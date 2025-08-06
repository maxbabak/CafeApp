using CafeApp.Core.DTOs;
using CafeApp.Core.Models;

namespace CafeApp.Core.Interfaces;

public interface IAuthenticationCustomerService
{
    Task<Customer> RegisterCustomerAsync(Customer customer, CancellationToken cts);
    Task<Customer> LoginCustomerAsync(LoginCustomerDto loginCustomerDto, CancellationToken cts);
}
