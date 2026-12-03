public class StandardShipment : Shipment
{
    protected override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
