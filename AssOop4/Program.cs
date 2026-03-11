using AssOop4.cinema;
using AssOop4.tickets;

namespace AssOop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();

            cinema.OpenCinema();

            StandardTicket s = new StandardTicket();
            s.TicketId = 1;
            s.MovieName = "Avengers";
            s.SeatNumber = 12;
            s.SetPrice(100);

            VIPTicket v = new VIPTicket();
            v.TicketId = 2;
            v.MovieName = "Batman";
            v.LoungeAccess = true;
            v.ServiceFee = 50;
            v.SetPrice(200, 1.5m);

            IMAXTicket i = new IMAXTicket();
            i.TicketId = 3;
            i.MovieName = "Avatar";
            i.Is3D = true;
            i.SetPrice(300);

            cinema.AddTicket(s);
            cinema.AddTicket(v);
            cinema.AddTicket(i);

            cinema.PrintAllTickets();

            Cinema.ProcessTicket(v);

            cinema.CloseCinema();
        }
    }
}
