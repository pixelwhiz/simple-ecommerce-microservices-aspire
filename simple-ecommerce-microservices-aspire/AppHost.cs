var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.AccountService>("AccountService");
builder.AddProject<Projects.ProductService>("ProductService");
builder.AddProject<Projects.TransactionService>("TransactionService");

builder.Build().Run();