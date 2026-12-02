//Question 1 a: class is best for complex data but struct for small or simple data
//class reference can be null but the struct can't be null
//class is the reference type but struct is a value type
// Question 1 b : class is more suitable beacause they support inheritance and code reusability

// Question 2 a: Shipment
// b:ExpressShipment
// c: the TrackingCode is the inherited by ExpressShipment
// d: makes code easier to maintain

using System;

public struct DeliveryAdress
{
    public string street { get; set; }
    public string city { get; set; }
    public string country { get; set; }

    public DeliveryAdress(string street, string city, string country)
    {
        this.street = street;
        this.city = city;
        this.country = country;
    }

    public override string ToString()
    {
        return street + ", " + city + ", " + country;
    }
}

public class Shipment
{
    public string TrackingCode { get; set; }
    public string Description { get; set; }
    public decimal Weight { get; set; }
    public decimal DeliveryFee { get; set; }
    public DeliveryAdress Destination { get; set; }

    public Shipment(string TrackingCode, string Description,
        decimal weight, decimal DeliveryFee, DeliveryAdress Destination)
    {
        if (string.IsNullOrWhiteSpace(TrackingCode))
            throw new ArgumentException("Invalid Tracking Code");

        if (weight < 0)
            throw new ArgumentException("Weight cannot be negative");

        if (DeliveryFee < 0)
            throw new ArgumentException("Delivery Fee cannot be negative");

        this.TrackingCode = TrackingCode;
        this.Description = Description;
        this.Weight = weight;
        this.DeliveryFee = DeliveryFee;
        this.Destination = Destination;
    }

    public Shipment(string TrackingCode, string Description,
        decimal Weight, decimal DeliveryFee,
        string street, string city, string country)
        : this(TrackingCode, Description, Weight, DeliveryFee,
            new DeliveryAdress(street, city, country))
    {
    }

    public virtual decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee < 0)
            throw new ArgumentException("Fee cannot be negative");

        DeliveryFee = newFee;
    }

    public virtual void printShipment()
    {
        Console.WriteLine("Tracking code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight + " kg");
        Console.WriteLine("Delivery Fee: " + DeliveryFee + "$");
        Console.WriteLine("Estimated Cost: " + EstimatedCost + "$");
        Console.WriteLine("Destination: " + Destination);
    }
}

public class StandardShipment : Shipment
{
    public StandardShipment(string TrackingCode, string Description,
        decimal Weight, decimal DeliveryFee, DeliveryAdress Destination)
        : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
    {
    }

    public override void printShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.printShipment();
    }
}

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(string TrackingCode, string Description,
        decimal Weight, decimal DeliveryFee,
        DeliveryAdress Destination, decimal ExtraFee)
        : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
    {
        if (ExtraFee < 0)
            throw new ArgumentException("ExtraFee cannot be negative");

        this.ExtraFee = ExtraFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public override void printShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.printShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee + "$");
    }
}

public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }

    public InternationalShipment(string TrackingCode, string Description,
        decimal Weight, decimal DeliveryFee, DeliveryAdress Destination,
        string DestinationCountry, decimal CustomsFee)
        : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
    {
        if (string.IsNullOrWhiteSpace(DestinationCountry))
            throw new ArgumentException("Invalid Country");

        if (CustomsFee < 0)
            throw new ArgumentException("Customs Fee cannot be negative");

        this.DestinationCountry = DestinationCountry;
        this.CustomsFee = CustomsFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public override void printShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.printShipment();
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee + "$");
    }
}

public class DeliveryCentre
{
    public string CentreName { get; set; }

    private Shipment[] _shipments = new Shipment[20];
    private int count = 0;

    public Shipment this[string TrackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (_shipments[i].TrackingCode == TrackingCode)
                    return _shipments[i];
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null || count >= 20)
            return false;

        if (this[shipment.TrackingCode] != null)
            return false;

        _shipments[count] = shipment;
        count++;

        Console.WriteLine("Shipment Added successfully.");

        return true;
    }

    public bool RemoveShipment(string TrackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (_shipments[i].TrackingCode == TrackingCode)
            {
                for (int j = i; j < count - 1; j++)
                {
                    _shipments[j] = _shipments[j + 1];
                }

                _shipments[count - 1] = null;
                count--;

                return true;
            }
        }

        return false;
    }

    public void printAllShipment()
    {
        Console.WriteLine("\n");
        Console.WriteLine("Delivery Center: " + CentreName);
        Console.WriteLine("");

        for (int i = 0; i < count; i++)
        {
            _shipments[i].printShipment();
            Console.WriteLine("");
        }
    }
}

class Program
{
    static void Main()
    {
        DeliveryCentre centre = new DeliveryCentre();

        Console.WriteLine("Enter Delivery Centre Name:");
        centre.CentreName = Console.ReadLine();

        Console.WriteLine("\nEnter Standard Shipment Data");

        Console.WriteLine("Tracking Code:");
        string code1 = Console.ReadLine();

        Console.WriteLine("Description:");
        string desc1 = Console.ReadLine();

        Console.WriteLine("Weight:");
        decimal weight1 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery Fee:");
        decimal fee1 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Street:");
        string street1 = Console.ReadLine();

        Console.WriteLine("City:");
        string city1 = Console.ReadLine();

        Console.WriteLine("Country:");
        string country1 = Console.ReadLine();

        DeliveryAdress adress1 =
            new DeliveryAdress(street1, city1, country1);

        StandardShipment standard =
            new StandardShipment(code1, desc1, weight1, fee1, adress1);

        Console.WriteLine("\nEnter Express Shipment Data");

        Console.WriteLine("Tracking Code:");
        string code2 = Console.ReadLine();

        Console.WriteLine("Description:");
        string desc2 = Console.ReadLine();

        Console.WriteLine("Weight:");
        decimal weight2 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery Fee:");
        decimal fee2 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Street:");
        string street2 = Console.ReadLine();

        Console.WriteLine("City:");
        string city2 = Console.ReadLine();

        Console.WriteLine("Country:");
        string country2 = Console.ReadLine();

        Console.WriteLine("Extra Fee:");
        decimal extraFee = decimal.Parse(Console.ReadLine());

        DeliveryAdress adress2 =
            new DeliveryAdress(street2, city2, country2);

        ExpressShipment express =
            new ExpressShipment(code2, desc2, weight2, fee2, adress2, extraFee);

        Console.WriteLine("\nEnter International Shipment Data");

        Console.WriteLine("Tracking Code:");
        string code3 = Console.ReadLine();

        Console.WriteLine("Description:");
        string desc3 = Console.ReadLine();

        Console.WriteLine("Weight:");
        decimal weight3 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery Fee:");
        decimal fee3 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Street:");
        string street3 = Console.ReadLine();

        Console.WriteLine("City:");
        string city3 = Console.ReadLine();

        Console.WriteLine("Country:");
        string country3 = Console.ReadLine();

        Console.WriteLine("Destination Country:");
        string destinationCountry = Console.ReadLine();

        Console.WriteLine("Customs Fee:");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAdress adress3 =
            new DeliveryAdress(street3, city3, country3);

        InternationalShipment international =
            new InternationalShipment(
                code3, desc3, weight3, fee3,
                adress3, destinationCountry, customsFee);

        centre.AddShipment(standard);
        centre.AddShipment(express);
        centre.AddShipment(international);

        centre.printAllShipment();

        Console.WriteLine("\nEnter Tracking Code to Search:");

        string searchCode = Console.ReadLine();

        Shipment found = centre[searchCode];

        if (found != null)
        {
            Console.WriteLine("Shipment Found!");
            found.printShipment();
        }
        else
        {
            Console.WriteLine("Shipment Not Found");
        }

        Console.WriteLine("\nEnter Tracking Code to Remove:");

        string removeCode = Console.ReadLine();

        bool removed = centre.RemoveShipment(removeCode);

        if (removed)
            Console.WriteLine("Shipment Removed Successfully");
        else
            Console.WriteLine("Shipment Not Found");

        Console.WriteLine("\nRemaining Shipments");

        centre.printAllShipment();
    }
}
