using AssignmentOop3;

namespace AssignmentOop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Part 01 Q1
            /*A) Abstraction in Object-Oriented Programming is the process of hiding complex 
             * internal details and showing only the essential features and functionality 
             * to the user.
             * In simple terms: it focuses on what an object does, not how it does it
             */
            /* B)Abstraction is considered one of the four pillars of Object-Oriented Programming
             * (along with Encapsulation, Inheritance, and Polymorphism) because it allows us to hide
             * complex implementation details and show only the essential feature
             * It helps manage complexity by focusing on what an object does rather than how it does it.
             * It makes the code cleaner, more modular, and easier to maintain.
             * It allows developers to work with high-level concepts without being overwhelmed by low-level details.
             * It promotes better design by defining clear interfaces (contracts) while keeping the internal logic hidden.
             */

            #endregion

            #region Part01 Q2
            /*A) Abstract:
             * Provides a base class with some shared implementation
             * Can have abstract methods and concrete (normal) methods
             * Can have instance variables, constants, and construct
             * Methods and fields can have any access modifier
             * A class can inherit from only one abstract class
             * Can have constructors
             * Interface:
             * Defines a pure contract (what a class must do)
             * Traditionally only abstract methods (in older versions).
             * Modern languages (like Java 8+) allow default and static methods
             * Can only have constants (public static final)
             * Methods are public by default
             * A class can implement multiple interfaces
             * Cannot have constructors
             */
            /* B) You would choose an Interface when:
             * You want to define a contract (a set of methods that must be implemented)
             * without providing any shared implementation or state.
             * A class needs to support multiple behaviors at the same time (multiple inheritance of type),
             * because a class can implement many interfaces but can inherit from only one class.
             * The focus is purely on what a class can do (capabilities), not on a shared hierarchy or common base code.
             * You are designing for flexibility and loose coupling (e.g., different payment methods, different shipment types,
             * different notification channels, etc.).
             * Use an Abstract Class instead when you have common code/fields that should be shared among related classes,
             * or when you want to force a clear “is-a” hierarchy with some default behavior.
             */
            /* c)
             * No, a class cannot inherit from multiple abstract classes.
             * In most OOP languages (including Java, C#, etc.), a class can extend only one class (whether abstract or concrete).
             * This is single inheritance of implementation.
             * Yes, a class can implement multiple interfaces.
             * This is one of the main advantages of interfaces — they allow a form of multiple inheritance of 
             * type/behavior without the problems of multiple inheritance of implementation.  
             */
            #endregion

            #region Part 02 Q8 Main()
            
            /// a. Create one StandardShipment.
            Console.WriteLine("Enter delaits about Standard Shipment");
            Console.Write("Tracking Code: ");
            string trackingCode = EnterStringNotNull();
            Console.Write("Description: ");
            string description = EnterStringNotNull();
            Console.Write("Weight: ");
            decimal weight = EnterNumberDecimal();
            Console.Write("Delivery Fee: ");
            decimal deliveryFee = EnterNumberDecimal();
            Console.Write("City: ");
            string city = EnterStringNotNullAndNotDigit();
            Console.Write("Street: ");
            string street = EnterStringNotNull();
            Console.Write("Building Number: ");
            int buildingNumber = EnterNumberIntger();     
            Shipment standard = new StandardShipment(trackingCode, description, weight, deliveryFee, city,street,buildingNumber);
            /// b. Create one ExpressShipment.
            Console.WriteLine("Enter delaits about Express Shipment");
            Console.Write("Tracking Code: ");
             trackingCode = EnterStringNotNull();
            Console.Write("Description: ");
             description = EnterStringNotNull();
            Console.Write("Weight: ");
             weight = EnterNumberDecimal();
            Console.Write("Delivery Fee: ");
             deliveryFee = EnterNumberDecimal();
            Console.Write("City: ");
             city = EnterStringNotNullAndNotDigit();
            Console.Write("Street: ");
             street = EnterStringNotNull();
            Console.Write("Building Number: ");
             buildingNumber = EnterNumberIntger();
            Console.Write("ExtraFee: ");
            decimal extra=EnterNumberDecimal();
            Shipment extraShipment = new ExpressShipment(trackingCode, description, weight, 
                deliveryFee, city, street, buildingNumber, extra);
            /// c. Create one InternationalShipment.
            Console.WriteLine("Enter delaits about International Shipmentt");
            Console.Write("Tracking Code: ");
            trackingCode = EnterStringNotNull();
            Console.Write("Description: ");
            description = EnterStringNotNull();
            Console.Write("Weight: ");
            weight = EnterNumberDecimal();
            Console.Write("Delivery Fee: ");
            deliveryFee = EnterNumberDecimal();
            Console.Write("City: ");
            city = EnterStringNotNullAndNotDigit();
            Console.Write("Street: ");
            street = EnterStringNotNull();
            Console.Write("Building Number: ");
            buildingNumber = EnterNumberIntger();
            Console.Write("Destination Country: ");
            string destCountry=EnterStringNotNull();
            Console.Write("CustomsFee: ");
            decimal custFee = EnterNumberDecimal();
            Shipment international = new InternationalShipment(trackingCode, description, weight,
                deliveryFee, city, street, buildingNumber, destCountry,custFee);
            /// d. Add all shipments to the DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(extraShipment);
            center.AddShipment(international);
            /// e. Print all shipment details.
            center.PrintAllShipments();
            /// f. Print the tracking status of every shipment.
            center.PrintTrackingStatuses();
            ///g. Print the insurance cost of every shipment.
            center.PrintCalculateInsurance();
            ///h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            ITrackable[] iTrackables = {(ITrackable)standard, (ITrackable)extraShipment, (ITrackable)international };
            foreach (ITrackable shipment in iTrackables)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
            ///i. Store the shipment objects in an IInsurable[] array and print their insurance values.
            IInsurable[] iInsurables = { (IInsurable)standard, (IInsurable)extraShipment, (IInsurable)international };
            foreach (IInsurable shipment in iInsurables)
            {
                Console.WriteLine($"shipment Insurance :{shipment.CalculateInsurance()}");
            }

            #endregion

        }
        static string EnterStringNotNull()
        {
            bool isempty = true;
            string code;
            do
            {
                code = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(code);
            } while (isempty);
            return code;
        }
        static decimal EnterNumberDecimal()
        {
            bool isNumber;
            decimal weight;
            do
            {
                isNumber = decimal.TryParse(Console.ReadLine(), out weight);
            } while (!isNumber);
            return weight;
        }
        static string EnterStringNotNullAndNotDigit()
        {
            bool isempty = true;
            bool isLatter = true;
            string city;
            do
            {
                city = Console.ReadLine();
                isempty = string.IsNullOrWhiteSpace(city);
                isLatter = city.Any(Char.IsDigit) ? true : false;
            } while (isempty || isLatter);
            return city;
        }
        static int EnterNumberIntger()
        {
            bool isNumber;
            int weight;
            do
            {
                isNumber = int.TryParse(Console.ReadLine(), out weight);
            } while (!isNumber);
            return weight;
        }
    }
}
