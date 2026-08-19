using Grpc.Core;
using OrderService.Protos;

namespace OrderService.Services
{
    public class OrderGrpcService : Protos.OrderService.OrderServiceBase
    {
        public override Task<GetOrderResponse> GetOrder(
            GetOrderRequest request,
            ServerCallContext serverCallContext)
        {
            var response = new GetOrderResponse()
            {
                Id = request.Id,
                CustomerName = "Cliente Simulação",
                Total = 150.50
            };

            return Task.FromResult(response);
        }

        public override Task<CreateOrderResponse> CreateOrder(
            CreateOrderRequest request,
            ServerCallContext serverCallContext)
        {
            var response = new CreateOrderResponse()
            {
                Id = Random.Shared.Next(1, 10000),
                CustomerName = request.CustomerName,
                Total = request.Total
            };

            return Task.FromResult(response);
        }
    }
}
