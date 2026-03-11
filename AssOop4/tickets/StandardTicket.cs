using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssOop4.tickets
{
    internal class StandardTicket : Ticket
    {
        public int SeatNumber { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("Seat Number: " + SeatNumber);
            Console.WriteLine("-------------------");
        }
    }
}
