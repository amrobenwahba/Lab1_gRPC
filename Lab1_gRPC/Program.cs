var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

var app = builder.Build();

app.MapGrpcService<FleetPulse.VehicleService.Services.VehicleService>();
app.MapGet("/", () => "This server only communicates via gRPC. Use a gRPC client.");

app.Run();
