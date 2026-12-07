using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System;
namespace Assignment_01_OOP_C50
{
    internal class Program
    {
        static void Main()
        {
            #region Q1
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
            //-------------------------------------------------------------------------------------------------------------
            //Struct is value type 
            //modifying the copied variabel dont affect the original variable .
            //--------------------------------------------------------------------------------------------------------------
            //b)  What happens when a Customer variable is copied into another variable and one variable modifies the object

            // class is refrance type 
            // tow variables refer to the same object modifying the object through one variable affect the other variable



            #endregion

            #region Q2
            // a) Identify at least three problems with this design from an encapsulation perspective.
            //-----------------------------------------------------
            //  1- all fields are public so anyone can access and modify them 

            //  2- There is no data validation to prevent invalid values

            //  3- The design dont provide data protection because the internal data is exposed
            //----------------------------------------
            // b) How can private fields and public properties improve this design?
            //----------------------------------------
            // private fields protect the data from direct access while public properties provide controlled access to read and modify the data
            // properties can also contain validation to prevent invalid values and improve encapsulation
            #endregion


            #region 1.Create a DeliveryAddress struct 
            //DeliveryAddress address1 =
            //new DeliveryAddress("Cairo", "Nasr Street", 10);

            //DeliveryAddress address2 = address1;

            //address2.City = "Giza";

            //Console.WriteLine("Original Address:");
            //Console.WriteLine(address1.GetFullAddress());

            //Console.WriteLine("Copied Address:");
            //Console.WriteLine(address2.GetFullAddress());

            #endregion


            #region 2.Ceate a Shipment struct

            //DeliveryAddress address =
            //    new DeliveryAddress("Cairo", "Nasr Street", 10);

            //Shipment shipment = new Shipment(
            //    "SH1001",
            //    "Laptop",
            //    5,
            //    20m,
            //    address
            //);

            //shipment.PrintShipment();

            //shipment.UpdateDeliveryFee(30m);

            //Console.WriteLine(" After Updating ");

            //shipment.PrintShipment();
            #endregion



            #region Create a DeliveryCenter struct 

            //DeliveryCenter center = new DeliveryCenter();

            //DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr Street", 10);

            //Shipment shipment1 = new Shipment(
            //    "SH1001", "Laptop", 5, 20m, address
            //);

            //Shipment shipment2 = new Shipment(
            //    "SH1002", "Mobile", 2, 15m, address
            //);

            //Console.WriteLine(center.AddShipment(shipment1));
            //Console.WriteLine(center.AddShipment(shipment2));

            //Console.WriteLine(" Shipment at index 0");
            //center[0].PrintShipment();
            //Console.WriteLine(" ----------------------------------------------------");
            //Console.WriteLine(" Shipment at index 0");

            //center["SH1002"].PrintShipment();

            #endregion


            #region Main

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" Enter Shipment {i + 1}");

                Console.Write("Tracking Code ");
                string code = Console.ReadLine() ?? "";

                Console.Write("Description ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Delivery Fee ");
                decimal fee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("City ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number ");
                int building = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);

                Shipment shipment = new Shipment(code, description , weight,fee, address);

                bool added = center.AddShipment(shipment);

                if (added)
                    Console.WriteLine("Shipment Add Successfully");
                else
                    Console.WriteLine("Delivery Center is Full");
            }


            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" Shipment Number {i + 1}");
                center[i].PrintShipment();
            }

            Console.Write(" Enter Tracking Code to Search ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment result = center[searchCode];

            if (!string.IsNullOrWhiteSpace(result.TrackingCode))
            {
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            DeliveryAddress address1 =new DeliveryAddress("Cairo", "Nasr Street", 10);

            DeliveryAddress address2 = address1;

            address2.City = "Giza";
            address2.Street = "Haram Street";
            address2.BuildingNumber = 20;

            Console.WriteLine(" Original Address ");

            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine(" copied Address ");

            Console.WriteLine(address2.GetFullAddress());


            #endregion









        }















    }
    }



            









