using System.Reflection.Metadata;
using System.Security.AccessControl;

namespace OOP02
{
    internal class Program
    {   //Part 01
        //answer the following questions:
        //a) what is the difference between a class and a struct?

        //class is a reference type -- Support inheritance -- created on the heap
        //struct is a value type -- not Support inheritance -- allocated inline or on the stack

        //b) why are classes more suitable than structs for large applications

        //Support inheritance --Support polymorphism-- allow encapsulation -- is reference type coping large object only the reference is copied.

        //Consider the following code:
        //public class Shipment
        //{
        //    public string TrackingCode { get; set; }
        //}
        //public class ExpressShipment : shipment
        //{
        //    public decimal ExtraFee { get; set;}
        //}

        //a) Which class is the parent class?   Shipment
        //b) Which class is the child class? ExpressShipment
        //c) What members are inherited by ExpressShipment? inherits the accessible members of Shipment => TrackingCode
        //d) Why is inheritance better than duplicating the same code in multiple classes? 
        //    reuse existing code instead of writing the same code again
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            Console.Write("Enter Center Name: ");
            center.CenterName = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("=== Standard Shipment ===");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuilding =int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =new DeliveryAddress( standardCity,standardStreet,standardBuilding);

            StandardShipment standardShipment =
                new StandardShipment( standardTrackingCode,standardDescription, standardWeight,standardFee, standardAddress);


            Console.WriteLine();
            Console.WriteLine("=== Express Shipment ===");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight =decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee =decimal.Parse(Console.ReadLine());


            DeliveryAddress expressAddress =new DeliveryAddress(expressCity,expressStreet,expressBuilding);


            ExpressShipment expressShipment =new ExpressShipment(expressTrackingCode,expressDescription,expressWeight,expressFee,expressAddress,extraFee );



            Console.WriteLine();
            Console.WriteLine("=== International Shipment ===");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode =Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription =Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight =decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalFee =decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity =Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("=== International Shipment ===");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode =Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription =Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight =decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet =Console.ReadLine();


            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    internationalAddress,
                    destinationCountry,
                    customsFee
                );


            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);


            Console.WriteLine();
            Console.WriteLine("Shipments added successfully.");


            Console.WriteLine();

            center.PrintAllShipments();

            Console.WriteLine();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];


            if (foundShipment != null)
            {
                Console.WriteLine();
                Console.WriteLine("Shipment Found:");

                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            Console.WriteLine();

            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed =center.RemoveShipment(removeCode);


            if (removed)
            {
                Console.WriteLine(
                    "Shipment removed successfully."
                );
            }
            else
            {
                Console.WriteLine(
                    "Shipment not found."
                );
            }

            Console.WriteLine();

            Console.WriteLine("=== Remaining Shipments ===");

            center.PrintAllShipments();


        }
    }
}
