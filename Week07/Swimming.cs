using System;

public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int minutes, int laps)
        : base(date, minutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return (_laps * 50.0 / 1000.0) * 0.62;
    }

    public override double GetSpeed()
    {
        int minutes = GetMinutes();
        if (minutes <= 0)
        {
            return 0.0;
        }
        return (GetDistance() / minutes) * 60.0;
    }

    public override double GetPace()
    {
        double distance = GetDistance();
        if (distance <= 0.0)
        {
            return 0.0;
        }
        return GetMinutes() / distance;
    }

    public override string GetSummary()
    {
        return $"{GetDate()} Swimming ({GetMinutes()} min) - Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile";
    }
}
