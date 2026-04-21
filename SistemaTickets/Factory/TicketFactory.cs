using System;
using SistemaTickets.Producto;

namespace SistemaTickets.Factory
{
    public abstract class TicketFactory
    {
        public abstract ITicket crearTicket();

        public ITicket Procesar()
        {
            ITicket ticket = crearTicket();
            ticket.abrir();
            ticket.gestionar();
            ticket.cerrar();
            return ticket;
        }
    }
}