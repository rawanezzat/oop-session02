namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region session02 oop
            #region Part 01 : Theoretical Questions
            #region Q1
            Console.WriteLine("----- Q1 -----");
            Console.WriteLine("-------A------");
            Console.WriteLine("the class store data in heap /struct store data in stack(inlien)\n" +
                              "class reference type/ struct value type\n" +
                              "inheritance is supported in class but not in struct\n" +
                              "class copy reference/ struct copy value\n" +
                              "class for complex data/ struct for simple data\n" +
                              "class can be null ,inheritance /struct cannot be null ,no inheritance");
            Console.WriteLine("-------B------");
            Console.WriteLine("because classes store data in the heap and the heap can be expanded as needed");

            #endregion
            #region Q2
            Console.WriteLine("----- Q2 -----");
            Console.WriteLine("-------A------");
            Console.WriteLine("the parent class is :shipment");

            Console.WriteLine("-------B------");
            Console.WriteLine("the child class is :ExpressShipment");
            Console.WriteLine("-------C------");
            Console.WriteLine("the inherited is : tracking code property");
            Console.WriteLine("-------D------");
            Console.WriteLine("if i need to modify i will modify in one place \n" +
                              "if want modify tracking code i will modify in shipment only");
            #endregion


            #endregion




            #region Part 02 : Practical
            DeliveryCenter center = new DeliveryCenter();
            //StandardShipment standard1 = new StandardShipment("SH-101", "Laptop", 3, 100, address1);
            //ExpressShipment express1 = new ExpressShipment("SH-102", "Mobile", 2, 80, address2, 30);
            //InternationalShipment international1 = new InternationalShipment("sh-103", "Books", 5, 50, address3, "usa", 15);

            //DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //DeliveryAddress address2 = new DeliveryAddress("Giza", "Faisal Street", 20);
            //DeliveryAddress address3 = new DeliveryAddress("Alexandria", "Corniche Street", 10);



            Console.WriteLine("enter center name:");
            center.CenterName = Console.ReadLine();

            //Console.WriteLine("enter shipment {0} details:");
            //Console.Write("Tracking Code: ");
            //string trackingCode = Console.ReadLine();
            //Console.Write("Description: ");
            //string description = Console.ReadLine();
            //Console.Write("Weight: ");
            //double weight = double.Parse(Console.ReadLine());
            //Console.Write("Delivery Fee: ");
            //decimal deliveryFee = decimal.Parse(Console.ReadLine());
            //Console.Write("City: ");
            //string city = Console.ReadLine();
            //Console.Write("Street: ");
            //string street = Console.ReadLine();
            //Console.Write("Building Number: ");
            //int buildingNumber = int.Parse(Console.ReadLine());

            //DeliveryAddress address1 = new DeliveryAddress(city, street, buildingNumber);
            //Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address1);

            //bool added = center.AddShipment(shipment);
            //Console.WriteLine(added ? "Shipment added successfully." : "Failed to add shipment.");
            //Console.WriteLine("---------------------------------------------------------------------");
            //standard
            Console.WriteLine("enter standerd shipment details:");
            Console.Write("Tracking Code: ");
            string sttrackingCode = Console.ReadLine();
            Console.Write("Description: ");
            string stdescription = Console.ReadLine();
            Console.Write("Weight: ");
            double stweight = double.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal stdeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string stcity = Console.ReadLine();
            Console.Write("Street: ");
            string ststreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int stbuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress address2 = new DeliveryAddress(stcity, ststreet, stbuildingNumber);
            StandardShipment standerdshipment = new StandardShipment(sttrackingCode, stdescription, stweight, stdeliveryFee, address2);

            bool addedstandard = center.AddShipment(standerdshipment);
            Console.WriteLine(addedstandard ? "standard Shipment added successfully." : "Failed to add shipment.");
            Console.WriteLine("---------------------------------------------------------------------");

            //Express
            Console.WriteLine("enter express shipment details:");
            Console.Write("Tracking Code: ");
            string extrackingCode = Console.ReadLine();
            Console.Write("Description: ");
            string exdescription = Console.ReadLine();
            Console.Write("Weight: ");
            double exweight = double.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal exdeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string excity = Console.ReadLine();
            Console.Write("Street: ");
            string exstreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int exbuildingNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("extraFee");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address3 = new DeliveryAddress(excity, exstreet, exbuildingNumber);
            ExpressShipment expressshipment = new ExpressShipment(extrackingCode, exdescription, exweight, exdeliveryFee, address3,extraFee);

            bool addedexpress = center.AddShipment(expressshipment);
            Console.WriteLine(addedexpress ? "Express Shipment added successfully." : "Failed to add shipment.");
            Console.WriteLine("---------------------------------------------------------------------");


            //International
            Console.WriteLine("enter International shipment details:");
            Console.Write("Tracking Code: ");
            string intrackingCode = Console.ReadLine();
            Console.Write("Description: ");
            string indescription = Console.ReadLine();
            Console.Write("Weight: ");
            double inweight = double.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: ");
            decimal indeliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string incity = Console.ReadLine();
            Console.Write("Street: ");
            string instreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int inbuildingNumber = int.Parse(Console.ReadLine());
            Console.Write("DestinationCountry");
            string destinationCountry = Console.ReadLine();
            Console.Write("CustomsFee");
            decimal customsFee = decimal.Parse(Console.ReadLine());


            DeliveryAddress address4 = new DeliveryAddress(incity, instreet, inbuildingNumber);
            InternationalShipment internationalShipment = new InternationalShipment(extrackingCode, exdescription, exweight, exdeliveryFee, address3,destinationCountry,customsFee);

            bool addedeinternational = center.AddShipment(internationalShipment);
            Console.WriteLine(addedeinternational ? "International Shipment added successfully." : "Failed to add shipment.");
            Console.WriteLine("---------------------------------------------------------------------");



            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine(" All Shipment");
            center.PrintAllShipments();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();




            Shipment result = center[searchCode];
            if (result != null)
            {
                Console.WriteLine($"Shipment found: {result.PrintShipment()}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("---------------------------");
            Console.Write("Enter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("remaining shipments");
            center.PrintAllShipments();

            #endregion


            #endregion

        }
    }
}
