using CafeApp.Core.DTOs.Inputs;
using CafeApp.Core.Interfaces;
using CafeApp.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeApp.Storage.Repositories;

public class AuthenticationCustomerRepository : IAuthenticationCustomerRepository
{
    private readonly CafeAppContext _context;
    public AuthenticationCustomerRepository(CafeAppContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsLoginAsync(string login, CancellationToken cts)
    {
        return _context.Customers.AnyAsync(x => x.Login == login, cts);
    }
    public Task<bool> ExistsEmailAsync(string email, CancellationToken cts)
    {
        return _context.Customers.AnyAsync(x => x.Email == email, cts);
    }

    public Task<Customer> GetCustomerByLoginAsync(string login, CancellationToken cts)
    {
        return _context.Customers.FirstOrDefaultAsync(x => x.Login.Equals(login), cts);
    }

    public async Task<Customer> RegisterCustomerAsync(Customer customer, CancellationToken cts)
    {
        _context.Customers.Add(customer);

        await _context.SaveChangesAsync(cts);

        return customer;
    } 
}
