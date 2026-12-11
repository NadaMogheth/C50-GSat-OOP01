using System;

namespace C50_GSat_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Question01
            /*
             a) DeliveryAddress is a struct (value type), so copying it makes a new independent copy.
                If we modify the copy, the original does NOT change.
             b) Customer is a class (reference type), so copying it copies the reference only.
                Both variables point to the same object, so if one modifies it, the other sees the change.
            */
            #endregion

            #region Part01 Question02
            /*
             a) Problems from encapsulation perspective:
                1- All fields are public, so anyone can change them directly.
                2- No validation (Weight can be negative or zero, DeliveryFee can be negative, Description can be null).
                3- The internal data is exposed, so we can't change the implementation later without breaking other code.
             b) Private fields + public properties:
                we can validate the value inside the setter, make a property read-only or private set,
                and control how the data is read and written.
            */
            #endregion

            #region Part02 Shipment Console Application

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"----- Shipment {i} -----");

                Console.Write("Tracking Code : ");
                string code = Console.ReadLine()!;

                Console.Write("Description : ");
                string description = Console.ReadLine()!;

                Console.Write("Weight : ");
                double weight = double.Parse(Console.ReadLine()!);

                Console.Write("Delivery Fee : ");
                decimal fee = decimal.Parse(Console.ReadLine()!);

                Console.Write("City : ");
                string city = Console.ReadLine()!;

                Console.Write("Street : ");
                string street = Console.ReadLine()!;

                Console.Write("Building Number : ");
                int building = int.Parse(Console.ReadLine()!);

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (!center.AddShipment(shipment))
                    Console.WriteLine("Delivery center is full");
            }

            Console.WriteLine();
            Console.WriteLine("===== All Shipments =====");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter tracking code to search : ");
            string searchCode = Console.ReadLine()!;

            Shipment found = center[searchCode];
            if (found.TrackingCode != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found");

            #endregion

            #region DeliveryAddress copy behavior
            Console.WriteLine();
            Console.WriteLine("===== DeliveryAddress copy =====");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir", 10);
            DeliveryAddress copy = original;
            copy.City = "Alexandria";
            copy.Street = "Corniche";
            copy.BuildingNumber = 99;

            Console.WriteLine($"Original : {original.GetFullAddress()}");
            Console.WriteLine($"Copy     : {copy.GetFullAddress()}");
            // the original did not change because struct is a value type (copy = new independent value)
            #endregion
        }
    }
}