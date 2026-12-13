public class Event
{
    private string _eventType;
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    public Event(string eventType, string title, string description, string date, string time, Address address)
    {
        _eventType = eventType;
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetStandardDetails()
    {
        return _title + "\n" + _description + "\n" + _date + " at " + _time + "\n" + _address.GetDisplayText();
    }

    public string GetShortDescription()
    {
        return _eventType + ": " + _title + " on " + _date;
    }

    // each kind of event adds its own info to this
    public virtual string GetFullDetails()
    {
        return "Event Type: " + _eventType + "\n" + GetStandardDetails();
    }
}
