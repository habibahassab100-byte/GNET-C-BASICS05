using System.ComponentModel;
using System.Security.Principal;

namespace GNET_C_BASICS05
{
    #region Question 1 
    //public struct DeliveryAddress
    //{
    //    public string City;
    //    public string Street;
    //}

    //public class Customer
    //{
    //    public string Name;
    //}
    #endregion
    #region Question 2
    //public struct Shipment
    //{
    //    private string description;
    //    private double weight;
    //    private decimal deliveryFee;
    //    // for example we use public properties to encapsulate the fields and add validation logic
    //    public double Weight
    //    {
    //        get { return weight; }

    //        set
    //        {
    //            if (value > 0)
    //            {
    //                weight = value;
    //            }
    //        }
    //    }
    //}
    #endregion
    #region THE PARCTICAL EXERCISE
    public struct DeliveryAddress {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get { return weight; }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
        }
        public Shipment(string trackingCode, string description,
                double weight, decimal deliveryFee,
                DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }

    }


    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            //DeliveryAddress address1 = new DeliveryAddress();
            //address1.City = "Cairo";

            //DeliveryAddress address2 = address1;

            //address2.City = "Alexandria";

            //Console.WriteLine(address1.City);
            //Console.WriteLine(address2.City);

            //Customer customer1 = new Customer();
            //customer1.Name = "Habiba";

            //Customer customer2 = customer1;

            //customer2.Name = "Sara";

            //Console.WriteLine(customer1.Name);
            #endregion

            #region Question 2
            // a)  Identify at least three problems with this design from an encapsulation perspective.
            //pour Encapsulation
            //No validation
            //No data protection
            // b) How can private fields and public properties improve this design?
            //We can improve this design by making the fields private instead of public, so that no one can change the data directly from outside the struct.
            //Then, we can use public properties with get and set to control how the data is accessed and modified.
            //We can also add validation inside the properties to make sure that only valid values are accepted,
            //such as preventing negative weights or delivery fees.

            #endregion
            #region THE PRACTICAL EXERCISE
            DeliveryAddress address1 =
            new DeliveryAddress("Cairo", "Nasr City", 10);

            Shipment shipment1 = new Shipment("SH001");

            Shipment shipment2 =
                new Shipment("SH002", "Laptop", 2, 100, address1);

            Console.WriteLine("===== Shipment 1 =====");
            shipment1.PrintShipment();

            Console.WriteLine();

            Console.WriteLine("===== Shipment 2 =====");
            shipment2.PrintShipment();


            #endregion
        }
    }
}
