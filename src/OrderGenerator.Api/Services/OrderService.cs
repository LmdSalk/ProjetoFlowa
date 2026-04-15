using OrderGenerator.Api.Dtos;
using OrderGenerator.Api.Fix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderGenerator.Api.Services
{
    public class OrderService
    {
        private static readonly string[] AllowedSymbols = { "PETR4", "VALE3", "VIIA4" };
        private static readonly string[] AllowedSides = { "Compra", "Venda" };

        private readonly FixSessionManager _fixSessionManager;

        public OrderService(FixSessionManager fixSessionManager)
        {
            _fixSessionManager = fixSessionManager;
        }

        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            var validationError = Validate(request);
            if (!string.IsNullOrWhiteSpace(validationError))
            {
                return new CreateOrderResponse
                {
                    Success = false,
                    Message = validationError
                };
            }

            if (!_fixSessionManager.IsLoggedOn())
            {
                return new CreateOrderResponse
                {
                    Success = false,
                    Message = "Sessão FIX não está conectada."
                };
            }

            var clOrdId = Guid.NewGuid().ToString("N");
            var sideValue = request.Side == "Compra" ? Side.BUY : Side.SELL;

            var order = new NewOrderSingle(
                new ClOrdID(clOrdId),
                new Symbol(request.Symbol),
                new Side(sideValue),
                new TransactTime(DateTime.UtcNow),
                new OrdType(OrdType.LIMIT));

            order.Set(new OrderQty(request.Quantity));
            order.Set(new Price(request.Price));
            order.Set(new HandlInst(HandlInst.AUTOMATED_EXECUTION_ORDER_PRIVATE_NO_BROKER_INTERVENTION));

            var waitTask = _fixSessionManager
                .GetApplication()
                .WaitForExecutionReportAsync(clOrdId, TimeSpan.FromSeconds(10));

            _fixSessionManager.Send(order);

            var executionReport = await waitTask;

            var responseText = executionReport.IsSetText()
                ? executionReport.Text.getValue()
                : "Resposta recebida com sucesso.";

            return new CreateOrderResponse
            {
                Success = true,
                Message = responseText,
                ClOrdId = clOrdId,
                Symbol = request.Symbol,
                Side = request.Side,
                Quantity = request.Quantity,
                Price = request.Price
            };
        }

        private static string? Validate(CreateOrderRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Symbol) ||
                !AllowedSymbols.Contains(request.Symbol))
            {
                return "Símbolo inválido. Use PETR4, VALE3 ou VIIA4.";
            }

            if (string.IsNullOrWhiteSpace(request.Side) ||
                !AllowedSides.Contains(request.Side))
            {
                return "Lado inválido. Use Compra ou Venda.";
            }

            if (request.Quantity <= 0 || request.Quantity >= 100000)
            {
                return "Quantidade inválida. Deve ser um inteiro positivo menor que 100000.";
            }

            if (request.Price <= 0 || request.Price >= 1000)
            {
                return "Preço inválido. Deve ser positivo e menor que 1000.";
            }

            if (request.Price * 100 != decimal.Truncate(request.Price * 100))
            {
                return "Preço inválido. Deve ser múltiplo de 0,01.";
            }

            return null;
        }
    }
}