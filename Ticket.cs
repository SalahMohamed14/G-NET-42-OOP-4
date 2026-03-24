using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_OOP_4
{
    internal class Ticket
    {
        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public decimal PriceAfterTax => Price * 1.14m;

        public virtual void PrintTicket()
        {
            Console.WriteLine($"ID: {TicketId}");
            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"After Tax: {PriceAfterTax}");
        }

        // Overloading
        public void SetPrice(decimal price)
        {
            Price = price;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
        }
    }
}
