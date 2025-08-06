using CafeApp;
using CafeApp.Core.DTOs.Inputs;
using CafeApp.Core.Models;

public class Program
{
    public static async Task Main(string[] args)
    {
        var cts = new CancellationTokenSource();
        while (true)
        {
            ShowMenu();
            //var context = new CafeAppContext();

            //var names = context.Set<User>().Select(x => x.FirstName);


            Console.Write("Enter number: ");
            var index = int.Parse(Console.ReadLine());

            switch (index)
            {
                case 1:
                    try
                    {
                        var tempCutomerDto = new LoginCustomerDto();
                        var customerServiceLog = Dependency.GetAuthenticationCustomerService();

                        Console.Write("\nEnter login: ");
                        tempCutomerDto.Login = Console.ReadLine();

                        Console.Write("\nEnter email: ");
                        tempCutomerDto.Email = Console.ReadLine();

                        Console.Write("\nEnter password: ");
                        tempCutomerDto.Password = Console.ReadLine();

                        var custom = await customerServiceLog.LoginCustomerAsync(tempCutomerDto, cts.Token);
                        Console.WriteLine($"Customer with id:{custom.Id} successfully login");
                    }
                    catch (ArgumentNullException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;
                case 2:
                    try
                    {
                        var tempCustomer = new Customer();
                        var customerServiceReg = Dependency.GetAuthenticationCustomerService();

                        Console.Write("\nEnter first name: ");
                        tempCustomer.FirstName = Console.ReadLine();
                        tempCustomer.FirstName = CapitalizeFirstLetter(tempCustomer.FirstName);

                        Console.Write("\nEnter last name: ");
                        tempCustomer.LastName = Console.ReadLine();
                        tempCustomer.LastName = CapitalizeFirstLetter(tempCustomer.LastName);

                        Console.Write("\nEnter birthday date: ");
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime bDate))
                        {
                            Console.WriteLine("\nEnter correct date!");
                            break;
                        }
                        tempCustomer.BirthDate = bDate;

                        Console.Write("\nEnter address: ");
                        tempCustomer.Address = Console.ReadLine();

                        Console.Write("\nEnter card: ");
                        tempCustomer.Card = Console.ReadLine();

                        Console.Write("\nEnter login: ");
                        tempCustomer.Login = Console.ReadLine();

                        Console.Write("\nEnter email: ");
                        tempCustomer.Email = Console.ReadLine();

                        Console.Write("\nEnter password: ");
                        tempCustomer.Password = Console.ReadLine();

                        await customerServiceReg.RegisterCustomerAsync(tempCustomer, cts.Token);
                        Console.WriteLine($"Customer with id:{tempCustomer.Id} successfully registered");
                        
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
            }
        }


        void ShowMenu()
        {
            Console.WriteLine("1. Login customer\n2. Register customer");
        }
        static string CapitalizeFirstLetter(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            return text.Substring(0, 1).ToUpper() + text.Substring(1).ToLower();
        }
    }
}
