using System;

class Program
{
    static StandardShipment ReadStandardShipment()
    {
        Console.WriteLine("\nEnter Standard Shipment Data");

        string trackingCode = ConsoleInput.ReadRequiredText("Tracking Code: ");
        string description = ConsoleInput.ReadRequiredText("Description: ");
        decimal weight = ConsoleInput.ReadPositiveDecimal("Weight: ");
        decimal deliveryFee = ConsoleInput.ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ConsoleInput.ReadAddress();

        return new StandardShipment(
            trackingCode,
            description,
            weight,
            deliveryFee,
            address);
    }

    static ExpressShipment ReadExpressShipment()
    {
        Console.WriteLine("\nEnter Express Shipment Data");

        string trackingCode = ConsoleInput.ReadRequiredText("Tracking Code: ");
        string description = ConsoleInput.ReadRequiredText("Description: ");
        decimal weight = ConsoleInput.ReadPositiveDecimal("Weight: ");
        decimal deliveryFee = ConsoleInput.ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ConsoleInput.ReadAddress();
        decimal extraFee = ConsoleInput.ReadNonNegativeDecimal("Extra Fee: ");

        return new ExpressShipment(
            trackingCode,
            description,
            weight,
            deliveryFee,
            address,
            extraFee);
    }

    static InternationalShipment ReadInternationalShipment()
    {
        Console.WriteLine("\nEnter International Shipment Data");

        string trackingCode = ConsoleInput.ReadRequiredText("Tracking Code: ");
        string description = ConsoleInput.ReadRequiredText("Description: ");
        decimal weight = ConsoleInput.ReadPositiveDecimal("Weight: ");
        decimal deliveryFee = ConsoleInput.ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ConsoleInput.ReadAddress();
        string country = ConsoleInput.ReadRequiredText("Destination Country: ");
        decimal customsFee = ConsoleInput.ReadNonNegativeDecimal("Customs Fee: ");

        return new InternationalShipment(
            trackingCode,
            description,
            weight,
            deliveryFee,
            address,
            country,
            customsFee);
    }

    static void AddToCenter(DeliveryCenter center, Shipment shipment)
    {
        if (center.AddShipment(shipment))
            Console.WriteLine("Shipment Added Successfully.");
        else
            Console.WriteLine("Delivery Center is full.");
    }

    static void Main()
    {
        string centerName = ConsoleInput.ReadRequiredText("Enter Delivery Center Name: ");
        DeliveryCenter center = new DeliveryCenter(centerName);

        Shipment standard = ReadStandardShipment();
        Shipment express = ReadExpressShipment();
        Shipment international = ReadInternationalShipment();

        Console.WriteLine();
        AddToCenter(center, standard);
        AddToCenter(center, express);
        AddToCenter(center, international);

        center.PrintAllShipments();

        string searchCode = ConsoleInput.ReadRequiredText("\nEnter Tracking Code to Search: ");
        Shipment found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("\nShipment Found:\n");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment Not Found.");
        }

        string removeCode = ConsoleInput.ReadRequiredText("\nEnter Tracking Code to Remove: ");

        if (center.RemoveShipment(removeCode))
            Console.WriteLine("\nShipment Removed Successfully.");
        else
            Console.WriteLine("\nShipment Not Found.");

        center.PrintRemainingShipments();
    }
}
