using CafeApp.Core.DTOs.Inputs;
using CafeApp.Core.Models;

namespace CafeApp.Core.Interfaces;

public interface IAuthenticationCustomerRepository
{
    Task<Customer> RegisterCustomerAsync(Customer customer,CancellationToken cts);
    Task<Customer> GetCustomerByLoginAsync(string login, CancellationToken cts);
    Task<bool> ExistsLoginAsync(string login, CancellationToken cts);
    Task<bool> ExistsEmailAsync(string email, CancellationToken cts);
}
