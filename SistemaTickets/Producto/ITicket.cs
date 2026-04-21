using System;

namespace SistemaTickets.Producto
{
    public interface ITicket
    {
        public void abrir();
        public void gestionar();
        public void cerrar();
    }
}
