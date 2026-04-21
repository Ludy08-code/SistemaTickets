using SistemaTickets.Producto;

namespace SistemaTickets.Factory
{
    public class ReclamoFactory : TicketFactory
    {
        public override ITicket crearTicket()
        {
            return new Reclamo();
        }
    }
}