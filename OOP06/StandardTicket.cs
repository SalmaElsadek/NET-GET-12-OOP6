using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using OOP02;

namespace OOP03
{
    public class StandardTicket : TicketDetails
    {
        public string seatNum { get; set; }
        public StandardTicket(string movieName, double price, string seat) : base(movieName, price)
        {
            this.seatNum = seat;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Seat: {seatNum}");
        }
        public override object Clone() => new StandardTicket(MovieName, Price, seatNum);

        public override double PriceAfterTax() => Price * 1.14;
        
    }
    public class VIPTicket : TicketDetails
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFee { get; } = 50;

        public VIPTicket(string movieName, double price, bool lounge): base(movieName, price) { 
            LoungeAccess = lounge;
        }
        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP");
        }
        public override object Clone() => new VIPTicket(MovieName, Price, LoungeAccess);

        public override double PriceAfterTax() => (Price + ServiceFee) * 1.14;
    }
    public class IMAXTicket : TicketDetails
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, double price, bool is3D) : base(movieName, price){
            Is3D = is3D;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($" | IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
        public override object Clone() => new IMAXTicket(MovieName, Price, Is3D);

        public override double PriceAfterTax() => (Is3D ? Price + 30 : Price) * 1.14;


    }
}
