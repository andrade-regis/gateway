var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpcClient<OrderService.Protos.OrderService.OrderServiceClient>(
    option =>
    {
        option.Address = new Uri("http://localhost:5001");
    });

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
