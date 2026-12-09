

namespace Assignment2_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01
            #region Question1
            // a) What is the difference between a class and a struct?
            // Class: A reference type and it stores a reference to the object in memory.
            // When we assign it to another variable, both variables refer to the same object.
            // Struct: A value type and it stores the actual value.
            // When we assign it to another variable, a copy of the value is created.

            // b) Why are classes more suitable than structs for large applications?
            // Classes are more suitable for large applications because they support inheritance,
            // polymorphism, and reference sharing. They also make it easier to
            // organize and manage complex objects and relationships between them.
            #endregion


            #region Question2
            // a) Which class is the parent class? Shipment class

            // b) Which class is the child class? ExpressShipment class

            // c) What members are inherited by ExpressShipment?
            // All public/protected members of Shipment: TrackingCode, Description,
            // Weight, DeliveryFee, Address, and the PrintShipment method.

            // d) Why is inheritance better than duplicating the same code in multiple classes?
            // Because it promotes code reusability, reduces redundancy,
            // makes the code easier to maintain and update, and achieves the DRY principle (Don't Repeat Yourself).
            #endregion


            #region part2

            // 1. Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // 2. Read Center Name
            Console.Write("Enter Center Name: ");
            center.CenterName = Console.ReadLine() ?? "";

            // Read Delivery Address
            Console.WriteLine("\n--- Delivery Address ---");

            Console.Write("Enter City: ");
            string city = Console.ReadLine() ?? "";

            Console.Write("Enter Street: ");
            string street = Console.ReadLine() ?? "";

            Console.Write("Enter Building Number: ");
            int buildingNumber = ReadInt();

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);


            // 3. Create StandardShipment
            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string standardCode = Console.ReadLine() ?? "";

            Console.Write("Enter Description: ");
            string standardDescription = Console.ReadLine() ?? "";

            Console.Write("Enter Weight: ");
            decimal standardWeight = ReadDecimal();

            Console.Write("Enter Delivery Fee: ");
            decimal standardFee = ReadDecimal();

            StandardShipment standard = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                address
            );


            // 4. Create ExpressShipment
            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string expressCode = Console.ReadLine() ?? "";

            Console.Write("Enter Description: ");
            string expressDescription = Console.ReadLine() ?? "";

            Console.Write("Enter Weight: ");
            decimal expressWeight = ReadDecimal();

            Console.Write("Enter Delivery Fee: ");
            decimal expressFee = ReadDecimal();

            Console.Write("Enter Extra Fee: ");
            decimal extraFee = ReadDecimal();

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                address,
                extraFee
            );


            // 5. Create InternationalShipment
            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Enter Tracking Code: ");
            string internationalCode = Console.ReadLine() ?? "";

            Console.Write("Enter Description: ");
            string internationalDescription = Console.ReadLine() ?? "";

            Console.Write("Enter Weight: ");
            decimal internationalWeight = ReadDecimal();

            Console.Write("Enter Delivery Fee: ");
            decimal internationalFee = ReadDecimal();

            Console.Write("Enter Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Enter Customs Fee: ");
            decimal customsFee = ReadDecimal();

            InternationalShipment international = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalFee,
                address,
                country,
                customsFee
            );


            // 6. Add Shipments to Center
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 7. Print All Shipments
            Console.WriteLine("\n--- All Shipments ---");
            Console.WriteLine($"Center Name: {center.CenterName}");

            center.PrintAllShipments();


            // 8. Search using Tracking Code Indexer
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 9. Remove Shipment
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 10. Print Remaining Shipments
            Console.WriteLine("\n--- Remaining Shipments ---");

            center.PrintAllShipments();

            Console.ReadKey();

            #endregion
        }

        // Helper methods: keep asking until the user enters a valid number
        static int ReadInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid number, try again: ");
            }
            return value;
        }

        static decimal ReadDecimal()
        {
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid number, try again: ");
            }
            return value;
        }
    }
}