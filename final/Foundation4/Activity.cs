using System;

public class Activity
{
    private DateTime _date;
    private int _lengthMinutes;

    public Activity(DateTime date, int lengthMinutes)
    {
        _date = date;
        _lengthMinutes = lengthMinutes;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public int GetLengthMinutes()
    {
        return _lengthMinutes;
    }

    // Distance is in miles. Derived classes override these three methods.
    public virtual double GetDistance()
    {
        return 0;
    }

    // Speed is in miles per hour.
    public virtual double GetSpeed()
    {
        return 0;
    }

    // Pace is in minutes per mile.
    public virtual double GetPace()
    {
        return 0;
    }

    // Derived classes override this so the summary shows the right activity name.
    protected virtual string GetActivityName()
    {
        return "Activity";
    }

    // Defined once here. It calls the virtual methods, so each derived class's
    // version runs automatically.
    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetActivityName()} ({_lengthMinutes} min): " +
               $"Distance {GetDistance():F1} miles, Speed {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
