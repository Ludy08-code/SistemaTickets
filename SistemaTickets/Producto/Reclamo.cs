using System;

namespace SistemaTickets.Producto
{
    public class Reclamo : ITicket
    {
        public void abrir()
        {
            Console.WriteLine("Reclamo recibiendo queja");
        }
        public void gestionar()
        {
            Console.WriteLine("Reclamo analizando caso");
        }
        public void cerrar()
        {
            Console.WriteLine("Reclamo emitiendo resolucion");
        }
    }
}
