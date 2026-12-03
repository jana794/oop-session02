using System;

public class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
        private set { trackingCode = value; }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    protected virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("TrackingCode cannot be empty.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.");

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero.");

        if (deliveryFee <= 0)
            throw new ArgumentException("DeliveryFee must be greater than zero.");

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    protected virtual void PrintExtraDetails()
    {
    }

    public void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine("Tracking Code  : " + TrackingCode);
        Console.WriteLine("Description    : " + Description);
        Console.WriteLine("Weight         : " + Weight + " KG");
        Console.WriteLine("Delivery Fee   : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination    : " + Destination.GetFullAddress());
        PrintExtraDetails();
        Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
    }
}