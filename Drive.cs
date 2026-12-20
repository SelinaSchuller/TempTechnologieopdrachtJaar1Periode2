using Avans.StatisticalRobot;

namespace Avans;

public static class Drive
{
    public const int Speed = 400;

    // 1.0 = no correction. Lower the factor of the motor that is too fast.
    public static double LeftFactor = 0.96;
    public static double RightFactor = 1;

    public static void Set(short left, short right)
    {
        short l = Correct(left, LeftFactor);
        short r = Correct(right, RightFactor);

        lock (RobotLock.Lock)
        {
            Robot.Motors(l, r);
        }
    }

    public static void Stop() => Set(0, 0);

    private static short Correct(short value, double factor)
    {
        double scaled = Math.Round(value * factor);
        return (short)Math.Clamp(scaled, short.MinValue, short.MaxValue);
    }
}