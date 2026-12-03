using System;

public class DeliveryCenter
{
    private const int Capacity = 20;

    private Shipment[] shipments;
    private int count;
    private string centerName;

    public string CenterName
    {
        get { return centerName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                centerName = value;
        }
    }

    public DeliveryCenter(string centerName)
    {
        if (string.IsNullOrWhiteSpace(centerName))
            throw new ArgumentException("CenterName cannot be empty.");

        CenterName = centerName;
        shipments = new Shipment[Capacity];
        count = 0;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return null;
        }
        set
        {
            if (index >= 0 && index < count && value != null)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            int index = FindIndex(trackingCode);

            return index >= 0 ? shipments[index] : null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || count >= shipments.Length)
            return false;

        shipments[count] = shipment;
        count++;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        int index = FindIndex(trackingCode);

        if (index < 0)
            return false;

        for (int i = index; i < count - 1; i++)
            shipments[i] = shipments[i + 1];

        shipments[count - 1] = null;
        count--;
        return true;
    }

    public void PrintAllShipments()
    {
        PrintShipments("Delivery Center : " + CenterName);
    }

    public void PrintRemainingShipments()
    {
        PrintShipments("Remaining Shipments");
    }

    private int FindIndex(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
                return i;
        }

        return -1;
    }

    private void PrintShipments(string title)
    {
        string line = new string('=', 42);

        Console.WriteLine();
        Console.WriteLine(line);
        Console.WriteLine(title);
        Console.WriteLine(line);

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();

            if (i < count - 1)
            {
                Console.WriteLine();
                Console.WriteLine(new string('-', 42));
                Console.WriteLine();
            }
        }
    }
}
