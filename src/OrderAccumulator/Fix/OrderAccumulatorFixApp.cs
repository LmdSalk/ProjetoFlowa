using OrderAccumulator.Models;
using QuickFix;
using QuickFix.Fields;
using QuickFix.FIX44;

namespace OrderAccumulator.Fix
{
    public class OrderAccumulatorFixApp : MessageCracker, IApplication
    {
        private readonly ExposureStore _exposureStore;

        public OrderAccumulatorFixApp(ExposureStore exposureStore)
        {
            _exposureStore = exposureStore;
        }

        public void OnCreate(SessionID sessionID)
        {
            Console.WriteLine($"[OnCreate] Sessão criada: {sessionID}");
        }

        public void OnLogon(SessionID sessionID)
        {
            Console.WriteLine($"[OnLogon] Logon realizado: {sessionID}");
        }

        public void OnLogout(SessionID sessionID)
        {
            Console.WriteLine($"[OnLogout] Logout realizado: {sessionID}");
        }

        public void ToAdmin(QuickFix.Message message, SessionID sessionID)
        {
            Console.WriteLine($"[ToAdmin] {message}");
        }

        public void FromAdmin(QuickFix.Message message, SessionID sessionID)
        {
            Console.WriteLine($"[FromAdmin] {message}");
        }

        public void ToApp(QuickFix.Message message, SessionID sessionID)
        {
            Console.WriteLine($"[ToApp] {message}");
        }

        public void FromApp(QuickFix.Message message, SessionID sessionID)
        {
            Console.WriteLine($"[FromApp] {message}");
            Crack(message, sessionID);
        }

        public void OnMessage(NewOrderSingle message, SessionID sessionID)
        {
            Console.WriteLine("[OnMessage] NewOrderSingle recebida.");

            var clOrdId = message.ClOrdID.getValue();
            var symbol = message.Symbol.getValue();
            var side = message.Side.getValue();
            var orderQty = message.OrderQty.getValue();
            var price = message.Price.getValue();

            var newExposure = _exposureStore.ApplyOrder(
                symbol,
                side,
                price,
                orderQty);

            Console.WriteLine("Ordem recebida:");
            Console.WriteLine($"  ClOrdID: {clOrdId}");
            Console.WriteLine($"  Symbol: {symbol}");
            Console.WriteLine($"  Side: {side}");
            Console.WriteLine($"  OrderQty: {orderQty}");
            Console.WriteLine($"  Price: {price}");
            Console.WriteLine($"  Nova exposição para {symbol}: {newExposure}");

            var executionReport = BuildExecutionReport(message, newExposure);
            Session.SendToTarget(executionReport, sessionID);
        }

        private ExecutionReport BuildExecutionReport(NewOrderSingle order, decimal exposure)
        {
            var executionReport = new ExecutionReport(
                new OrderID(Guid.NewGuid().ToString("N")),
                new ExecID(Guid.NewGuid().ToString("N")),
                new ExecType(ExecType.FILL),
                new OrdStatus(OrdStatus.FILLED),
                order.Symbol,
                order.Side,
                new LeavesQty(0),
                new CumQty(order.OrderQty.getValue()),
                new AvgPx(order.Price.getValue()));

            executionReport.Set(order.ClOrdID);
            executionReport.Set(order.OrderQty);
            executionReport.Set(order.Price);

            executionReport.SetField(new LastQty(order.OrderQty.getValue()));
            executionReport.SetField(new LastPx(order.Price.getValue()));
            executionReport.SetField(
                new QuickFix.Fields.Text(
                    $"Ordem processada com sucesso. Exposição atual de {order.Symbol.getValue()}: {exposure:F2}"
                )
            );

            return executionReport;
        }
    }
}