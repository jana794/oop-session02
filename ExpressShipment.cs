using System;

public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    protected override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        if (extraFee < 0)
            throw new ArgumentException("ExtraFee must be greater than or equal to zero.");

        ExtraFee = extraFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine("Extra Fee      : " + ExtraFee + " EGP");
    }
}