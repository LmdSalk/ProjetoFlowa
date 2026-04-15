using System.Collections.Concurrent;

namespace OrderAccumulator.Models;

public class ExposureStore
{
    private readonly ConcurrentDictionary<string, decimal> _exposures = new();

    public decimal ApplyOrder(string symbol, char side, decimal price, decimal quantity)
    {
        var value = price * quantity;

        var signedValue = side switch
        {
            '1' => value,   // Buy
            '2' => -value,  // Sell
            _ => throw new ArgumentException("Lado inválido.")
        };

        return _exposures.AddOrUpdate(
            symbol,
            signedValue,
            (_, currentValue) => currentValue + signedValue);
    }

    public decimal GetExposure(string symbol)
    {
        return _exposures.TryGetValue(symbol, out var exposure)
            ? exposure
            : 0m;
    }

    public IReadOnlyDictionary<string, decimal> GetAll()
    {
        return _exposures;
    }
}