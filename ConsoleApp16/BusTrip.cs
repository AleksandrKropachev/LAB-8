
using System;

[Serializable]
public class BusTrip
{
    private int _id;
    private string _destination;
    private DateTime _departureTime;
    private int _platform;
    private double _price;

    public int Id
    {
        get { return _id; }
        set { _id = value; }
    }

    public string Destination
    {
        get { return _destination; }
        set { _destination = value; }
    }

    public DateTime DepartureTime
    {
        get { return _departureTime; }
        set { _departureTime = value; }
    }

    public int Platform
    {
        get { return _platform; }
        set { _platform = value; }
    }

    public double Price
    {
        get { return _price; }
        set { _price = value; }
    }

    public BusTrip()
    {
        _id = 0;
        _destination = string.Empty;
        _departureTime = DateTime.MinValue;
        _platform = 0;
        _price = 0.0;
    }

    public BusTrip(
        int id,
        string destination,
        DateTime time,
        int platform,
        double price)
    {
        _id = id;
        _destination = destination;
        _departureTime = time;
        _platform = platform;
        _price = price;
    }

    public override string ToString()
    {
        return string.Format(
        "{0,-5} {1,-10} {2,-23} {3,-8} {4,-10}",
        "| " +
        _id, " | " + 
        _destination, " | " +
        _departureTime, " | " +
        _platform, " | " +
        _price + " | " );
    }
}
