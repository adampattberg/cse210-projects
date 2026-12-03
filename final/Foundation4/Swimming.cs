using System;

public class Swimming : Activity
{
    private const int LapLengthMeters = 50;
    private const double MilesPerKilometer = 0.62;

    private int _laps;

    public Swimming(DateTime date, int lengthMinutes, int laps)
        : base(date, lengthMinutes)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        // Dividing by 1000.0 (not 1000) keeps the math as decimals instead of whole numbers.
        double kilometers = _laps * LapLengthMeters / 1000.0;
        return kilometers * MilesPerKilometer;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLengthMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / GetDistance();
    }

    protected override string GetActivityName()
    {
        return "Swimming";
    }
}
