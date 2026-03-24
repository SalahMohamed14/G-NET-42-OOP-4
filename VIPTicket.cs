using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class VIPTicket :Ticket
    {
        public bool Is3D { get; set; }

        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge: {LoungeAccess}");
            Console.WriteLine($"Service Fee: {ServiceFee}");
            Console.WriteLine("Type: VIP");
            Console.WriteLine("--------------------");
        }
    }
}
