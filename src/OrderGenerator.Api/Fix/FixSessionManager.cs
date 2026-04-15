using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;
using QuickFix.Transport;
using System.Reflection;

namespace OrderGenerator.Api.Fix;

public class FixSessionManager : IDisposable
{
    private readonly OrderGeneratorFixApp _app;
    private readonly SocketInitiator _initiator;

    public FixSessionManager(OrderGeneratorFixApp app)
    {
        _app = app;

        var exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
                     ?? AppContext.BaseDirectory;

        var configPath = Path.Combine(exePath, "Config", "quickfix.initiator.cfg");

        if (!File.Exists(configPath))
            throw new FileNotFoundException($"Arquivo de configuração FIX não encontrado em: {configPath}");

        SessionSettings settings = new SessionSettings(configPath);
        IMessageStoreFactory storeFactory = new FileStoreFactory(settings);
        ILogFactory logFactory = new FileLogFactory(settings);

        _initiator = new SocketInitiator(_app, storeFactory, settings, logFactory);
    }

    public void Start()
    {
        _initiator.Start();
    }

    public void Stop()
    {
        _initiator.Stop();
    }

    public SessionID GetSessionId()
    {
        var sessionId = _app.GetSessionId();

        if (sessionId is null)
            throw new InvalidOperationException("Sessão FIX ainda não foi criada.");

        return sessionId;
    }

    public bool IsLoggedOn()
    {
        return _app.IsLoggedOn;
    }

    public void Send(Message message)
    {
        var sessionId = GetSessionId();
        Session.SendToTarget(message, sessionId);
    }

    public OrderGeneratorFixApp GetApplication()
    {
        return _app;
    }

    public void Dispose()
    {
        Stop();
    }
}