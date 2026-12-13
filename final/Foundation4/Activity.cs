using System;

public abstract class Activity
{
    private string _name;
    private string _date;
    private int _minutes;

    protected Activity(string name, string date, int minutes)
    {
        _name = name;
        _date = date;
        _minutes = minutes;
    }

    protected int GetMinutes()
    {
        return _minutes;
    }

    // each activity overrides these with its own math
    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public string GetSummary()
    {
        return _date + " " + _name + " (" + _minutes + " min) - "
            + "Distance: " + Math.Round(GetDistance(), 2) + " km, "
            + "Speed: " + Math.Round(GetSpeed(), 1) + " kph, "
            + "Pace: " + Math.Round(GetPace(), 2) + " min per km";
    }
}
