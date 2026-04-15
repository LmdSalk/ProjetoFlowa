using OrderAccumulator.Fix;
using OrderAccumulator.Models;
using QuickFix;
using QuickFix.Logger;
using QuickFix.Store;
using System.Reflection;

Console.WriteLine("Iniciando OrderAccumulator...");

var exposureStore = new ExposureStore();
var app = new OrderAccumulatorFixApp(exposureStore);

var exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
             ?? AppContext.BaseDirectory;

var configPath = Path.Combine(exePath, "Config", "quickfix.acceptor.cfg");

if (!File.Exists(configPath))
{
    Console.WriteLine($"Arquivo de configuração não encontrado em: {configPath}");
    return;
}

SessionSettings settings = new SessionSettings(configPath);
IMessageStoreFactory storeFactory = new FileStoreFactory(settings);
ILogFactory logFactory = new FileLogFactory(settings);
IApplication application = app;

ThreadedSocketAcceptor acceptor = new ThreadedSocketAcceptor(application, storeFactory, settings, logFactory);

try
{
    acceptor.Start();
    Console.WriteLine("OrderAccumulator em execução.");
    Console.WriteLine("Aguardando conexão FIX na porta 5001...");
    Console.WriteLine("Pressione ENTER para encerrar.");

    Console.ReadLine();
}
catch (Exception ex)
{
    Console.WriteLine("Erro ao iniciar o OrderAccumulator:");
    Console.WriteLine(ex);
}
finally
{
    acceptor.Stop();
    Console.WriteLine("OrderAccumulator finalizado.");
}
