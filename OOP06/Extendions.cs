using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using OOP02;

namespace OOP06
{
    public static class Extendions
    {
            public static string GenerateReceipt(this TicketDetails t)
            {
                return $"========== RECEIPT ==========\n" +
                       $"  Movie    : {t.MovieName}\n" +
                       $"  Type     : {t.GetType().Name}\n" +
                       $"  Price    : {t.Price}\n" +
                       $"  Final    : {t.PriceAfterTax():F2}\n" +
                       $"  Status   : {(t.IsBooked ? "Booked" : "Not Booked")}\n" +
                       $"=============================";
            }

            public static double GetTotalRevenue(this TicketDetails[] tickets)
            {
                double total = 0;
                foreach (var t in tickets) total += t.PriceAfterTax();
                return total;
            }
        }
}
