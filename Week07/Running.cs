using System;

public class Running : Activity
{
    private double _distance;

    public Running(string date, int minutes, double distance)
        : base(date, minutes)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        int minutes = GetMinutes();
        if (minutes <= 0)
        {
            return 0.0;
        }
        return (_distance / minutes) * 60.0;
    }

    public override double GetPace()
    {
        if (_distance <= 0.0)
        {
            return 0.0;
        }
        return GetMinutes() / _distance;
    }

    public override string GetSummary()
    {
        return $"{GetDate()} Running ({GetMinutes()} min) - Distance {GetDistance():0.0} miles, Speed {GetSpeed():0.0} mph, Pace: {GetPace():0.0} min per mile";
    }
}
