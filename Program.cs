namespace Avans;

public class Program
{
    public static void Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

        var driver = new AutonomousDriver(new DistanceSensor(26));
        driver.Run(cts.Token);
    }
}
