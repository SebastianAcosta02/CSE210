public class OutdoorGathering : Event
{
    private string _forecast;

    public OutdoorGathering(string title, string description, string date, string time, Address address, string forecast)
        : base("Outdoor Gathering", title, description, date, time, address)
    {
        _forecast = forecast;
    }

    public override string GetFullDetails()
    {
        return base.GetFullDetails() + "\nWeather: " + _forecast;
    }
}
