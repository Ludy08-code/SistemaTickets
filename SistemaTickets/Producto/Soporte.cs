using System;

namespace SistemaTickets.Producto
{
    public class Soporte : ITicket
    {
        public void abrir()
        {
            Console.WriteLine("Soporte abriendo ticket");
        }
        public void gestionar()
        {
            Console.WriteLine("Soporte revisando problema");
        }
        public void cerrar()
        {
            Console.WriteLine("Soporte cerrando ticket");
        }
    }
}
