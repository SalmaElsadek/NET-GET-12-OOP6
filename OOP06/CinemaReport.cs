using System;
using System.Linq;
using System.Net.Sockets;
using OOP02;

namespace OOP06
{
    public partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets (from Cinema.Reporting) ---");
            foreach (var t in tickets)
            {
                if (t != null) t.Print(); 
            }
        }

        public TicketDetails[] GetAllTickets() => tickets.ToArray();

        public static void ProcessTicket(TicketDetails t)
        {
            if (t != null) t.Print();
        }
    }
}