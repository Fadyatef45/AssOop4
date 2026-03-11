using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssOop4.tickets
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine("3D Movie: " + Is3D);
            Console.WriteLine("-------------------");
        }
    }
}
