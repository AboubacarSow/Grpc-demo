using Grpc.Core;
using grpc_server;

namespace Services;

public class CustomersService(ILogger<CustomersService> logger) : Customer.CustomerBase
{
    private readonly ILogger<CustomersService> logger = logger;

    public override Task<CustomerModel> GetCustomerInfo(CustomerLookupModel request, ServerCallContext context)
    {
        var model = new CustomerModel();
        if(request.UserId == 1)
        {
            model.FirstName = "Aissatou";
            model.LastName = "Barry";
            model.Age =22;
            model.IsAlive =true;
        }
        else if(request.UserId == 2)
        {
            model.FirstName = "Samba";
            model.LastName = "Diallo";
            model.Age =25;
            model.IsAlive =true;
        }
        else
        {
            model.FirstName = "Moussa";
            model.LastName = "Sow";
            model.Age =23;
            model.IsAlive =true;
        }
        logger.LogInformation("Retrieving info for customer with :{userID}",request.UserId);
        return Task.FromResult(model);
    }


    public override async Task GetNewCustomers(NewCustomerRequest request, 
    IServerStreamWriter<CustomerModel> responseStream,
     ServerCallContext context)
    {
        List<CustomerModel> customers = new List<CustomerModel>()
        {
            new()
            {
                FirstName = "Aissatou",
                LastName = "Barry",
                EmailAddress = "aissatoubarry@gmail.com",
                Age =22
            },
            new()
            {
                FirstName = "Samba",
                LastName = "Diallo",
                EmailAddress = "sambadiallo@gmail.com",
                Age = 28

            },
            new()
            {
                FirstName = "Moussa",
                LastName = "Sow",
                EmailAddress = "moussasow@gmail.com",
                Age = 23

            },
            new()
            {
                FirstName = "Ibrahim",
                LastName = "Bah",
                EmailAddress = "ibrahimbah@gmail.com",
                Age =25

            }
        };

        foreach(var customer in customers)
        {
            await Task.Delay(1000);
            await responseStream.WriteAsync(customer);
        }
    }

}

