using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class Cinema
    {
        private Ticket[] tickets = new Ticket[10];
        private int count = 0;

        public void Open()
        {
            Console.WriteLine("Cinema Opened");
        }

        public void Close()
        {
            Console.WriteLine("Cinema Closed");
        }

        public void AddTicket(Ticket t)
        {
            tickets[count++] = t;
        }

        public void PrintAllTickets()
        {
            for (int i = 0; i < count; i++)
            {
                tickets[i].PrintTicket(); // polymorphism هنا
            }
        }

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket(); // polymorphism
        }
    }
}
