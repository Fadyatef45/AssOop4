using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssOop4.tickets
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("Lounge Access: " + LoungeAccess);
            Console.WriteLine("Service Fee: " + ServiceFee);
            Console.WriteLine("-------------------");
        }
    }
}
