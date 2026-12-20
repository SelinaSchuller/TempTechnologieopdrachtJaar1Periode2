using Avans.StatisticalRobot;

namespace Avans;

/// <summary>
/// Dunne wrapper om de ultrasone sensor. Meet alleen, beslist niets.
/// </summary>
public class DistanceSensor
{
    private readonly Ultrasonic _sensor;

    public DistanceSensor(byte pin)
    {
        _sensor = new Ultrasonic(pin);
    }

    /// <summary>
    /// Geeft de gemeten afstand in centimeters.
    /// </summary>
    public int GetDistanceCm()
    {
        lock (RobotLock.Lock)
        {
            return _sensor.GetUltrasoneDistance();
        }
    }
}