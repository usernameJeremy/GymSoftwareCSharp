var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.GymSoftware_ApiService>("apiservice");

builder.AddProject<Projects.GymSoftware_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
