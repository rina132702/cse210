using System;

public class Address
{
    private string _streetAddress;
    private string _city;
    private string _state;
    private string _country;

    public Address(string streetAddress, string city,
                   string state, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
    }

    public bool IsInUSA()
    {
        return _country.Equals("USA",
            StringComparison.OrdinalIgnoreCase)
            || _country.Equals("United States",
            StringComparison.OrdinalIgnoreCase)
            || _country.Equals("United States of America",
            StringComparison.OrdinalIgnoreCase);
    }

    public string GetFullAddress()
    {
        return $"{_streetAddress}\n" +
               $"{_city}, {_state}\n" +
               $"{_country}";
    }
}