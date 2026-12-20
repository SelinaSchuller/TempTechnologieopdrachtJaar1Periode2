namespace Avans;

/// <summary>
/// State machine die de robot autonoom laat rijden met soepel optrekken en afremmen.
/// </summary>
public class AutonomousDriver
{
    // --- Instellingen ---
    // CruiseSpeedPercent : rijsnelheid na het optrekken, in %
    // StepPercent        : hoeveel de snelheid per ronde omhoog of omlaag gaat, in %
    // BrakeDistanceCm    : de robot remt als de afstand deze waarde of lager is, in cm
    // LoopDelayMs        : pauze per ronde van de hoofdloop (meetinterval), in ms
    // MaxMotorValue      : motorwaarde bij 100% snelheid
    // _previousDistance  : vorige meting, voor het filter in GetSafeDistance

    private const int CruiseSpeedPercent = 60;
    private const int StepPercent = 10;
    private const int BrakeDistanceCm = 30;
    private const int LoopDelayMs = 100;
    private const int MaxMotorValue = 400;
    private int _previousDistance = int.MaxValue;

    private readonly DistanceSensor _sensor;
    private RobotState _state = RobotState.Idle;
    private int _speedPercent = 0;

    public AutonomousDriver(DistanceSensor sensor)
    {
        _sensor = sensor;
    }

    public void Run(CancellationToken token)
    {
        // Wacht 1 seconde en gooi de eerste meting weg: die is na het opstarten vaak 0
        Thread.Sleep(1000);
        GetSafeDistance();

        while (!token.IsCancellationRequested)
        {
            int distance = GetSafeDistance();

            RobotState previous = _state;
            UpdateState(distance);
            ExecuteState();
            Log(distance, previous != _state);

            Thread.Sleep(LoopDelayMs);
        }

        Drive.Stop();
    }

    /// <summary>Bepaalt naar welke staat hij moet wisselen.</summary>
    private void UpdateState(int distance)
    {
        bool obstacleClose = distance <= BrakeDistanceCm;

        // Gesimuleerde stopopdracht
        bool randomStop = Random.Shared.Next(15) == 12;

        switch (_state)
        {
            case RobotState.Idle:
                // Gesimuleerde startopdracht
                bool randomStart = Random.Shared.Next(15) == 12;
                if (randomStart && !obstacleClose)
                    _state = RobotState.Accelerating;
                break;

            case RobotState.Accelerating:
                if (obstacleClose || randomStop)
                    _state = RobotState.Decelerating;
                else if (_speedPercent >= CruiseSpeedPercent)
                    _state = RobotState.Cruising;
                break;

            case RobotState.Cruising:
                if (obstacleClose || randomStop)
                    _state = RobotState.Decelerating;
                break;

            case RobotState.Decelerating:
                if (_speedPercent <= 0)
                    _state = RobotState.Idle;
                break;
        }
    }

    /// <summary>Voert de actie uit die bij de huidige staat hoort.</summary>
    private void ExecuteState()
    {
        switch (_state)
        {
            case RobotState.Idle:
                _speedPercent = 0;
                break;
            case RobotState.Accelerating:
                _speedPercent = Math.Min(_speedPercent + StepPercent, CruiseSpeedPercent);
                break;
            case RobotState.Cruising:
                _speedPercent = CruiseSpeedPercent;
                break;
            case RobotState.Decelerating:
                _speedPercent = Math.Max(_speedPercent - StepPercent, 0);
                break;
        }

        short motorValue = (short)(MaxMotorValue * _speedPercent / 100);
        // Beide motoren dezelfde waarde; Drive corrigeert zelf als een motor langzamer is
        Drive.Set(motorValue, motorValue);
    }

    /// <summary>
    /// Geeft de laagste van de laatste twee metingen. Een losse te hoge
    /// uitschieter (bijv. 521cm) wordt zo genegeerd, een lage waarde (ook 0) niet.
    /// </summary>
    private int GetSafeDistance()
    {
        int current = _sensor.GetDistanceCm();
        int safe = Math.Min(current, _previousDistance);
        _previousDistance = current;
        return safe;
    }

    private void Log(int distance, bool stateChanged)
    {
        Console.WriteLine($"Staat: {_state} | Afstand: {distance}cm | Snelheid: {_speedPercent}%");

        // De LCD alleen bijwerken bij een staatswissel, dat is rustiger en sneller.
        if (stateChanged)
            StatusDisplay.ShowString($"{_state} {_speedPercent}%");
    }
}