var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.products>("products");

builder.AddProject<Projects.transactions>("transactions");

builder.AddProject<Projects.accounts>("accounts");



builder.Build().Run();