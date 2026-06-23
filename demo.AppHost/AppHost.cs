var builder = DistributedApplication.CreateBuilder(args);
var bus = builder.AddAzureServiceBus("bus").RunAsEmulator();
var cola = bus.AddServiceBusQueue("cola");

builder.AddAsbEmulatorUi("emulador", bus);

builder.AddProject<Projects.ApiA>("apia").WithExternalHttpEndpoints().WithReference(bus);
builder.AddProject<Projects.ApiB>("apib").WithExternalHttpEndpoints().WithReference(bus);

builder.Build().Run();