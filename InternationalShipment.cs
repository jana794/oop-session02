using System;

public class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    protected override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (string.IsNullOrWhiteSpace(destinationCountry))
            throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");

        if (customsFee < 0)
            throw new ArgumentException("CustomsFee must be greater than or equal to zero.");

        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine("Dest. Country  : " + DestinationCountry);
        Console.WriteLine("Customs Fee    : " + CustomsFee + " EGP");
    }
}