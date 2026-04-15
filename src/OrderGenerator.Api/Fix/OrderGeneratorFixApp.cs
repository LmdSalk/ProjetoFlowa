using QuickFix;
using QuickFix.FIX44;
using System.Collections.Concurrent;

namespace OrderGenerator.Api.Fix;

public class OrderGeneratorFixApp : MessageCracker, IApplication
{
    private SessionID? _sessionId;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<ExecutionReport>> _pendingOrders = new();

    public bool IsLoggedOn { get; private set; }

    public SessionID? GetSessionId()
    {
        return _sessionId;
    }

    public Task<ExecutionReport> WaitForExecutionReportAsync(string clOrdId, TimeSpan timeout)
    {
        var tcs = new TaskCompletionSource<ExecutionReport>(TaskCreationOptions.RunContinuationsAsynchronously);

        if (!_pendingOrders.TryAdd(clOrdId, tcs))
            throw new InvalidOperationException("Já existe uma ordem pendente com esse ClOrdID.");

        var cts = new CancellationTokenSource(timeout);
        cts.Token.Register(() =>
        {
            if (_pendingOrders.TryRemove(clOrdId, out var pending))
            {
                pending.TrySetException(new TimeoutException("Tempo esgotado aguardando resposta FIX."));
            }
        });

        return tcs.Task;
    }

    public void OnCreate(SessionID sessionID)
    {
        _sessionId = sessionID;
        Console.WriteLine($"[OnCreate] Sessão criada: {sessionID}");
    }

    public void OnLogon(SessionID sessionID)
    {
        _sessionId = sessionID;
        IsLoggedOn = true;
        Console.WriteLine($"[OnLogon] Logon realizado: {sessionID}");
    }

    public void OnLogout(SessionID sessionID)
    {
        IsLoggedOn = false;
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

    public void OnMessage(ExecutionReport message, SessionID sessionID)
    {
        Console.WriteLine("[OnMessage] ExecutionReport recebido.");

        var clOrdId = message.IsSetClOrdID()
            ? message.ClOrdID.getValue()
            : null;

        if (string.IsNullOrWhiteSpace(clOrdId))
            return;

        if (_pendingOrders.TryRemove(clOrdId, out var pending))
        {
            pending.TrySetResult(message);
        }
    }
}