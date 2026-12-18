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

        }
    }
}
