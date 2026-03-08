using Grpc.Core;
using Grpc.Net.Client;
using grpc_server;

var channel = GrpcChannel.ForAddress("https://localhost:7026");
var client = new Customer.CustomerClient(channel);

var input = new CustomerLookupModel()
{
    UserId = 1
};

var result = client.GetCustomerInfo(input);

Console.WriteLine($"---- Customer Info with Id:{input.UserId} ----");

Console.WriteLine($"FirstName: \t{result.FirstName}");
Console.WriteLine($"LastName:\t{result.LastName}");
Console.WriteLine($"Age:\t{result.Age}");

Console.WriteLine($"---- New Customers Info ----");

using var remoteCall = client.GetNewCustomers(new NewCustomerRequest());
var counter =0;
while(await remoteCall.ResponseStream.MoveNext())
{
    var currentCustomer = remoteCall.ResponseStream.Current;
    Console.WriteLine($"{++counter}. {currentCustomer.FirstName} {currentCustomer.LastName}, {currentCustomer.Age} years old| Email:{currentCustomer.EmailAddress}");
    
}
//var reply = await client.
Console.ReadLine();
