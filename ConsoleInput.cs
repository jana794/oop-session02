using System;

public static class ConsoleInput
{
    public static string ReadRequiredText(string message)
    {
        string input;

        do
        {
            Console.Write(message);
            input = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(input));

        return input.Trim();
    }

    public static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a valid positive number.");
        }
    }

    public static decimal ReadNonNegativeDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;

            Console.WriteLine("Enter a valid number greater than or equal to zero.");
        }
    }

    public static int ReadBuildingNumber(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;

            Console.WriteLine("Enter a valid building number.");
        }
    }

    public static DeliveryAddress ReadAddress()
    {
        string city = ReadRequiredText("City: ");
        string street = ReadRequiredText("Street: ");
        int buildingNumber = ReadBuildingNumber("Building Number: ");

        return new DeliveryAddress(city, street, buildingNumber);
    }
}
