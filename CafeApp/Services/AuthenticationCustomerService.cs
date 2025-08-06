using CafeApp.Core.DTOs;
using CafeApp.Core.Interfaces;
using CafeApp.Core.Models;

namespace CafeApp.Services;

public class AuthenticationCustomerService : IAuthenticationCustomerService
{
    private readonly IAuthenticationCustomerRepository _authRep;
    public AuthenticationCustomerService(IAuthenticationCustomerRepository authRep)
    {
        _authRep = authRep;
    }
    public async Task<Customer> LoginCustomerAsync(LoginCustomerDto loginCustomerDto, CancellationToken cts)
    {
        var customer = await _authRep.GetCustomerByLoginAsync(loginCustomerDto.Login,cts);
        if (customer == null)
        {
            throw new ArgumentNullException("Login not found", nameof(loginCustomerDto.Login));
        }

        if (!IsValidPasswordLog(loginCustomerDto.Password, customer.Password))
        {
            throw new ArgumentException("Bad password", nameof(loginCustomerDto.Password));
        }

        if (!IsValidEmailLog(loginCustomerDto.Email, customer.Email))
        {
            throw new ArgumentException("Bad email", nameof(loginCustomerDto.Email));
        }
        return customer;
    }

    public async Task<Customer> RegisterCustomerAsync(Customer customer, CancellationToken cts)
    {
        if (!IsValidFirstNameReg(customer.FirstName))
        {
            throw new ArgumentException("First name cannot be null or empty or space", nameof(customer.FirstName));
        }
        if (!IsValidLastNameReg(customer.LastName))
        {
            throw new ArgumentException("Last name cannot be null or empty or space", nameof(customer.LastName));
        }
        if (!IsValidBDateReg(customer.BirthDate))
        {
            throw new ArgumentException("Date of birth is invalid or outside the acceptable range.", nameof(customer.BirthDate));
        }
        if (await IsValidLoginRegAsync(customer.Login,cts))
        {
            throw new ArgumentException("Login must be unique!", nameof(customer.Login));
        }
        if (await IsValidEmailRegAsync(customer.Email, cts))
        {
            throw new ArgumentException("Email must be unique!", nameof(customer.Email));
        }
        if (!IsValidPasswordReg(customer.Password))
        {
            throw new ArgumentException("Invaid password!", nameof(customer.Password));
        }
        if (!IsValidAddressReg(customer.Address))
        {
            throw new ArgumentException("Address cannot be null or empty or space", nameof(customer.Address));
        }
        if (!IsValidCardReg(customer.Card))
        {
            throw new ArgumentException("Card cannot be null or empty or space", nameof(customer.Card));
        }

        customer.Password = BCrypt.Net.BCrypt.HashPassword(customer.Password);
        
        await _authRep.RegisterCustomerAsync(customer, cts);
        return customer;
    }

    private bool IsValidPasswordLog(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
    private bool IsValidEmailLog(string email, string secondEmail)
    {
        return email.Equals(secondEmail);
    }

    private bool IsValidFirstNameReg(string firtsName)
    {
        return !string.IsNullOrEmpty(firtsName.Trim());
    }
    private bool IsValidLastNameReg(string lastName)
    {
        return !string.IsNullOrEmpty(lastName.Trim());
    }
    private bool IsValidBDateReg(DateTime BDate)
    {
        var age = DateTime.Now.Year - BDate.Year;

        return age > 3 && age < 100;
    }
    private Task<bool> IsValidLoginRegAsync(string login,CancellationToken cts)
    {
        if (string.IsNullOrEmpty(login.Trim()))
        {
            return Task.FromResult(true);
        }
        return _authRep.ExistsLoginAsync(login, cts);     
    }
    private Task<bool> IsValidEmailRegAsync(string email, CancellationToken cts)
    {
        if (string.IsNullOrEmpty(email.Trim()) || !email.EndsWith("@gmail.com"))
        {
            return Task.FromResult(true);
        }
        return _authRep.ExistsEmailAsync(email, cts);
    }
    private bool IsValidPasswordReg(string password)
    {
        return password.Length >= 8 && !string.IsNullOrEmpty(password.Trim());
    }
    private bool IsValidAddressReg(string address)
    {
        return !string.IsNullOrEmpty(address.Trim());
    }
    private bool IsValidCardReg(string card)
    {
        return !string.IsNullOrEmpty(card.Trim());
    }
}
