using System.Net.Sockets;
using OOP02;
using OOP03;

namespace OOP06
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Q01
            /*
             * Q01
            Abstraction is the process of exposing only what the user needs and hiding how it is implemented.

            Abstraction decides WHAT to show — Encapsulation decides HOW to protect what's hidden.

            Abstraction: You see a "Battery Icon" on the vending machine's maintenance screen. You don't care about the voltage.
            Encapsulation: The actual float voltage variable is hidden and protected. Only the battery's own internal sensors can update it.
             */
            #endregion
            #region Q02
            /*
             Q02
            Scenario	            Interface	Abstract Class
        Multiple inheritance needed	    ✔	        ✖
        Shared implementation required	✖	        ✔
        Represents a capability	        ✔	        ✖
        Has constructors / fields	    ✖	        ✔

        Use Interface when it answer "What you can do" that Defines roles & capabilities.
        Use Abstract Class when it answer "What you are" that Defines identity & shared behavior

             */
            #endregion
            #region Q03
            /*
             a)No, you cannot. The Appliance class is marked with the abstract keyword.
             b)These modifiers chossen based on how much access they wanted to give the "child" classes.
             c)It will return "Standby".
              Why?Toaster class does not have its own Status() method. Because Toaster inherits from Appliance, and the Appliance
               Status() method is virtual with a default implementation the Toaster take that default.
             */
            #endregion
            #region Q04
            /*
             a)A partial class allows you to split a single class definition across multiple files — the compiler merges them into one class.
            Why splitting?  Organize large classes, Team collaboration, Enable code generation,Protect manual code

             b)A partial method is declared in one part of a partial class and optionally implemented in another part.
              will the code still compile? Why?Yes, If you don't implement the partial method, the compiler removes the call entirely — no error, no overhead
              
            c)An extension method lets you add new methods to an existing type without modifying its source code,
            without inheritance, and without recompiling.
            Rules:1️-static class 
                  2-static method
                  3️-this on 1st param

            d) Log: result = 20
               $20.00
             */
            #endregion
            #endregion
            #region Part02
            Cinema newCinema = new Cinema();
            newCinema.OpenCinema();

            StandardTicket s = new StandardTicket("Inception", 150, "A-5");
            VIPTicket v = new VIPTicket("Avengers", 200, true);
            IMAXTicket i = new IMAXTicket("Dune", 180, false);
            s.Book();
            v.Book();
            i.Book();
            newCinema.AddTicket(s);
            newCinema.AddTicket(v);
            newCinema.AddTicket(i);
            newCinema.PrintAllTickets();

            Console.WriteLine("\n --- Polymorphism: Final Price per Ticket ---");
            TicketDetails[] ticketArray = newCinema.GetAllTickets();
            foreach (var t in ticketArray)
            {
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.PriceAfterTax():F2}");
            }

            Console.WriteLine("\n --- Extension Method: Receipt ---");
            Console.WriteLine(v.GenerateReceipt());

            Console.WriteLine("\n --- Extension Method: Total Revenue ---");
            Console.WriteLine($"Total Revenue: {ticketArray.GetTotalRevenue():F2}");

            newCinema.CloseCinema();
            #endregion

        }
    }
}
