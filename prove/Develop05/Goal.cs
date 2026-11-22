// Base class for every kind of goal.
public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Each goal type decides how many points it awards when recorded.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    // Text shown in the goal list, e.g. "[ ] Run (Run a marathon)".
    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_name} ({_description})";
    }

    // Single line used when saving to a file.
    public abstract string GetStringRepresentation();
}
