public abstract class Event
{
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private Address _address;

    protected Event(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetDescription()
    {
        return _description;
    }

    public string GetDate()
    {
        return _date;
    }

    public string GetTime()
    {
        return _time;
    }

    public Address GetAddress()
    {
        return _address;
    }

    // Shared by every event type, so it only lives here in the base class.
    public string GetStandardDetails()
    {
        return $"{_title}\n{_description}\nDate: {_date}\nTime: {_time}\nAddress:\n{_address.GetFullAddress()}";
    }

    // Shared by every event type. The type name comes from the derived class.
    public string GetShortDescription()
    {
        return $"{GetEventType()}: {_title} on {_date}";
    }

    // Each derived class adds its own specific information.
    public abstract string GetFullDetails();

    // Each derived class reports what kind of event it is.
    protected abstract string GetEventType();
}
