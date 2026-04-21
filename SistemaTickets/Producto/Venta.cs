using System;

namespace SistemaTickets.Producto
{
    public class Venta : ITicket
    {
        public void abrir()
        {
            Console.WriteLine("Venta registrando pedido");
        }
        public void gestionar()
        {
            Console.WriteLine("Venta procesando pago");
        }
        public void cerrar()
        {
            Console.WriteLine("Venta entregando recibo");
        }
    }
}
