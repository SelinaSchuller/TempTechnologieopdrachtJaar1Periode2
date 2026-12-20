using Avans.StatisticalRobot;

namespace Avans;

public static class StatusDisplay
{
    private const double MaxMillivolts = 10000;

    private static readonly LCD16x2 _lcd = new LCD16x2(0x3E);

    public static void ShowBattery()
    {
        double mv;
        lock (RobotLock.Lock)
        {
            mv = Robot.ReadBatteryMillivolts();
        }

        double percentage = Math.Clamp(mv / MaxMillivolts * 100.0, 0.0, 100.0);
        ShowString($"Batterij: {percentage:F0}%");
        Console.WriteLine($"Battery millivolt {mv}");
    }

    public static void ShowString(string text)
    {
        lock (RobotLock.Lock)
        {
            _lcd.SetText(text);
        }
    }
}