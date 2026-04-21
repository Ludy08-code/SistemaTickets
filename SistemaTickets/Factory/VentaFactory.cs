using SistemaTickets.Producto;

namespace SistemaTickets.Factory
{
    public class VentaFactory : TicketFactory
    {
        public override ITicket crearTicket()
        {
            return new Venta();
        }
    }
}