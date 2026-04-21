using SistemaTickets.Producto;

namespace SistemaTickets.Factory
{
    public class SoporteFactory : TicketFactory
    {
        public override ITicket crearTicket()
        {
            return new Soporte();
        }
    }
}