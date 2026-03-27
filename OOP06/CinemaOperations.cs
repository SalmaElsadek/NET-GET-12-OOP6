using System;
using System.Collections.Generic;
using System.Net.Sockets;
using OOP02;

namespace OOP06
{
    public partial class Cinema
    {
        private List<TicketDetails> tickets = new List<TicketDetails>();

        private Projector projector = new Projector();

        public void OpenCinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Open();
        }

        public void CloseCinema()
        {
            Console.WriteLine("\n========== Cinema Closed ==========");
            projector.Close();
        }

        public void AddTicket(TicketDetails t)
        {
            tickets.Add(t);
        }
    }

    public class Projector
    {
        public void Open() => Console.WriteLine("Projector started.");
        public void Close() => Console.WriteLine("Projector stopped.");
    }
}