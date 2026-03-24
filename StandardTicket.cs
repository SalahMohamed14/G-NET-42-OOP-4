using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class StandardTicket : Ticket
    {
        public int SeatNumber { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Seat: {SeatNumber}");
            Console.WriteLine("Type: Standard");
            Console.WriteLine("--------------------");
        }
    }
}
