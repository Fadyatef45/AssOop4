using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssOop4.tickets
{
    internal class Ticket
    {
        
            public int TicketId { get; set; }
            public string MovieName { get; set; }
            public decimal Price { get; set; }

            public decimal PriceAfterTax
            {
                get { return Price * 1.1m; }
            }

            public virtual void PrintTicket()
            {
                Console.WriteLine("Ticket Id: " + TicketId);
                Console.WriteLine("Movie: " + MovieName);
                Console.WriteLine("Price: " + Price);
                Console.WriteLine("Price After Tax: " + PriceAfterTax);
            }

            // Method Overloading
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
