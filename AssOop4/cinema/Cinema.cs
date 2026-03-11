using AssOop4.tickets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssOop4.cinema
{
    internal class Cinema
    {
        Ticket[] tickets = new Ticket[10];
        int count = 0;

        public void OpenCinema()
        {
            Console.WriteLine("Cinema Opened");
        }

        public void CloseCinema()
        {
            Console.WriteLine("Cinema Closed");
        }

        public void AddTicket(Ticket t)
        {
            tickets[count] = t;
            count++;
        }

        public void PrintAllTickets()
        {
            foreach (Ticket t in tickets)
            {
                if (t != null)
                {
                    t.PrintTicket();
                }
            }
        }

        public static void ProcessTicket(Ticket t)
        {
            t.PrintTicket();
        }
    }
}
