# OOP 02 - Smart Delivery Management System

## Part 01: Theoretical Questions

### Question 1

*a) What is the difference between a class and a struct?*

| Feature | Class | Struct |
|---|---|---|
| Type | Reference type | Value type |
| Stored in | Heap (the variable holds a reference on the stack) | Inline (on the stack or inside the containing object) |
| Assignment | Copies the reference, so both variables point to the same object | Copies the value, so each variable has its own independent copy |
| Inheritance | Supported | Not supported (a struct can only implement interfaces) |
| Default constructor | Provided only if no constructor is defined | Parameterless constructor always exists |
| Null | Can be null | Cannot be null (unless Nullable<T>) |
| Best for | Complex data with behavior, inheritance and shared state | Small, simple data with better performance |

*b) Why are classes more suitable than structs for large applications?*

- Classes support inheritance and polymorphism, which allows code reuse and extensibility (for example Shipment and its derived types).
- Classes are passed by reference, so large objects are not copied on every assignment or method call, which avoids performance and memory overhead.
- Several parts of the application can share and update the same object (shared state), for example one Shipment held by a DeliveryCenter.
- Classes can be null, which allows modeling "no object yet" or "not found" results.
- Large structs are expensive to copy and can cause bugs when a modified copy is mistaken for the original.

### Question 2

csharp
public class Shipment
{
    public string TrackingCode { get; set; }
}

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }
}


*a) Which class is the parent class?*

Shipment (the base class).

*b) Which class is the child class?*

ExpressShipment (the derived class).

*c) What members are inherited by ExpressShipment?*

ExpressShipment inherits the TrackingCode property from Shipment. Constructors are not inherited, and ExtraFee is not inherited because it is declared in ExpressShipment itself.

*d) Why is inheritance better than duplicating the same code in multiple classes?*

- It removes code duplication: common members are written once in the base class.
- It is easier to maintain: a fix or change in the base class applies to all derived classes.
- It reduces bugs caused by copies of the same code drifting apart.
- It enables polymorphism: a Shipment variable can hold any derived shipment and behave according to its real type.
- It models the real "IS-A" relationship (ExpressShipment IS-A Shipment).

---

## Part 02: Practical

### Project Structure

| File | Description |
|---|---|
| DeliveryAddress.cs | struct kept as a value object |
| Shipment.cs | Base class (converted from struct) |
| StandardShipment.cs | Derived class, no extra members |
| ExpressShipment.cs | Derived class with ExtraFee |
| InternationalShipment.cs | Derived class with DestinationCountry and CustomsFee |
| DeliveryCenter.cs | Container class (converted from struct), capacity 20 |
| ConsoleInput.cs | Reusable input and validation helpers |
| Program.cs | Console application (Main) |

### Class Relationships


Shipment
├── StandardShipment
├── ExpressShipment
└── InternationalShipment


### Design Explanation

*1. Why Shipment and DeliveryCenter became classes and DeliveryAddress stayed a struct*

- Shipment needs inheritance, which structs do not support.
- DeliveryCenter holds an array and mutable state that must be shared, so it is a reference type.
- DeliveryAddress is a small, simple value object with no identity, so a struct fits it.

*2. Changes made to Shipment while keeping Assignment 01 functionality*

- Weight changed from double to decimal as required.
- Removed this = default; because it is only valid in structs.
- Kept all validation rules, constructor overloading, EstimatedCost, UpdateDeliveryFee() and PrintShipment().
- EstimatedCost is now virtual so derived classes can override it.
- PrintShipment() uses the Template Method pattern: the base class prints the common fields and calls the protected virtual PrintExtraDetails() hook, which derived classes override to print their own fields. The shipment title comes from the protected virtual ShipmentType property.

*3. Constructor chaining*

Each derived constructor passes the inherited values to the base constructor with : base(...), then initializes its own members. The base constructor always runs first.

csharp
public ExpressShipment(string trackingCode, string description, decimal weight,
    decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
    : base(trackingCode, description, weight, deliveryFee, destination)


*4. Overriding EstimatedCost*

| Class | Formula |
|---|---|
| StandardShipment | DeliveryFee + (Weight * 5) (inherited) |
| ExpressShipment | DeliveryFee + (Weight * 5) + ExtraFee |
| InternationalShipment | DeliveryFee + (Weight * 5) + CustomsFee |

Derived classes call base.EstimatedCost and add their own fee, so the base formula is not duplicated.

*5. Validation*

- ExtraFee >= 0 and CustomsFee >= 0: enforced in the constructors (throws ArgumentException) and in the property setters (invalid values are ignored, same style as Assignment 01).
- DestinationCountry: cannot be null, empty or whitespace.
- Console input: ConsoleInput keeps asking until a valid value is entered (positive numbers for weight and delivery fee, non-negative numbers for extra fee and customs fee, non-empty text for names and codes).

*6. DeliveryCenter*

- CenterName property with validation.
- Private Shipment[] array with capacity 20.
- Both indexers from Assignment 01 are kept (by index and by tracking code). Since Shipment is now a class, they return null when nothing matches, instead of default.
- AddShipment() is kept and returns false when the center is full.
- RemoveShipment(string trackingCode): finds the shipment, shifts the following items one position to the left to avoid gaps, decrements the count and returns true; returns false if not found.
- PrintAllShipments() prints every stored shipment. PrintRemainingShipments() reuses the same private printing logic with a different title.

*7. Polymorphism in action*

All three shipment types are stored in the same Shipment[] array. Calling PrintShipment() or reading EstimatedCost on each element runs the version that belongs to the real object type.

### Program Flow (Main)

1. Read the center name and create the DeliveryCenter.
2. Create and read one StandardShipment.
3. Create and read one ExpressShipment.
4. Create and read one InternationalShipment.
5. Add the shipments to the delivery center.
6. Print all shipments.
7. Search for a shipment using the tracking code indexer.
8. Remove one shipment using its tracking code.
9. Print the remaining shipments.

### How to Run

bash
dotnet build
dotnet run


---

## Program Output

The following run was executed on the final project.

### Input

| Shipment | Tracking Code | Description | Weight | Delivery Fee | Address | Extra Data |
|---|---|---|---|---|---|---|
| Standard | Sh001 | laptop | 3 | 80 | 10 tahrir, cairo | - |
| Express | sh002 | mobile phone | 60 | 30 | 5 cornishe, alex | Extra Fee: 20 |
| International | sh003 | television | 120 | 700 | 8 x, Germany | Destination Country: nemsa, Customs Fee: 100 |

Search code: sh002. Remove code: sh003.

### Console Session


Enter Delivery Center Name: Cairo Center

Enter Standard Shipment Data
Tracking Code: Sh001
Description: laptop
Weight: 3
Delivery Fee: 80
City: cairo
Street: tahrir
Building Number: 10

Enter Express Shipment Data
Tracking Code: sh002
Description: mobile phone
Weight: 0
Enter a valid positive number.
Weight: 60
Delivery Fee: 30
City: alex
Street: cornishe
Building Number: 5
Extra Fee: 20

Enter International Shipment Data
Tracking Code: sh003
Description: television
Weight: 120
Delivery Fee: 00
Enter a valid positive number.
Delivery Fee:
Enter a valid positive number.
Delivery Fee: 700
City: Germany
Street: x
Building Number: 8
Destination Country: nemsa
Customs Fee: 100

Shipment Added Successfully.
Shipment Added Successfully.
Shipment Added Successfully.

==========================================
Delivery Center : Cairo Center
==========================================
Standard Shipment

Tracking Code  : Sh001
Description    : laptop
Weight         : 3 KG
Delivery Fee   : 80 EGP
Destination    : 10 tahrir, cairo
Estimated Cost : 95 EGP

------------------------------------------

Express Shipment

Tracking Code  : sh002
Description    : mobile phone
Weight         : 60 KG
Delivery Fee   : 30 EGP
Destination    : 5 cornishe, alex
Extra Fee      : 20 EGP
Estimated Cost : 350 EGP

------------------------------------------

International Shipment

Tracking Code  : sh003
Description    : television
Weight         : 120 KG
Delivery Fee   : 700 EGP
Destination    : 8 x, Germany
Dest. Country  : nemsa
Customs Fee    : 100 EGP
Estimated Cost : 1400 EGP

Enter Tracking Code to Search: sh002

Shipment Found:

Express Shipment

Tracking Code  : sh002
Description    : mobile phone
Weight         : 60 KG
Delivery Fee   : 30 EGP
Destination    : 5 cornishe, alex
Extra Fee      : 20 EGP
Estimated Cost : 350 EGP

Enter Tracking Code to Remove: sh003

Shipment Removed Successfully.

==========================================
Remaining Shipments
==========================================
Standard Shipment

Tracking Code  : Sh001
Description    : laptop
Weight         : 3 KG
Delivery Fee   : 80 EGP
Destination    : 10 tahrir, cairo
Estimated Cost : 95 EGP

------------------------------------------

Express Shipment

Tracking Code  : sh002
Description    : mobile phone
Weight         : 60 KG
Delivery Fee   : 30 EGP
Destination    : 5 cornishe, alex
Extra Fee      : 20 EGP
Estimated Cost : 350 EGP


### Output Verification

| Shipment | Calculation | Result |
|---|---|---|
| Standard | 80 + (3 * 5) | 95 EGP |
| Express | 30 + (60 * 5) + 20 | 350 EGP |
| International | 700 + (120 * 5) + 100 | 1400 EGP |

### What the Output Demonstrates

- *Inheritance and constructor chaining*: all three shipment types are created through the base Shipment constructor.
- *Method overriding*: each type prints its own title and extra fields, and EstimatedCost uses a different formula per type.
- *Polymorphism*: all shipments are stored in one Shipment[] array and printed through the same call.
- *Input validation*: a weight of 0 and delivery fees of 00 and an empty value were rejected with Enter a valid positive number. until a valid value was entered.
- *Indexer search*: sh002 was found using the tracking code indexer and printed as an Express Shipment.
- *Removal*: sh003 was removed, and only Sh001 and sh002 remain in the delivery center.
- *Note*: tracking code search is case-sensitive, so Sh001 and sh001 are different codes






