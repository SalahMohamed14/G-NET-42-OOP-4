using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"3D: {Is3D}");
            Console.WriteLine("Type: IMAX");
            Console.WriteLine("--------------------");
        }
    }
}
