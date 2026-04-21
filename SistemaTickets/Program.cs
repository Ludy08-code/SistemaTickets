using System;
using SistemaTickets.Producto;
using SistemaTickets.Factory;

Console.WriteLine("Prueba Factory Method de Tickets");
Console.WriteLine("---------------------------------");

TicketFactory miFabrica;

// probando el de soporte
miFabrica = new SoporteFactory();
ITicket ticket1 = miFabrica.crearTicket();
miFabrica.Procesar();
Console.WriteLine("Ticket creado: " + ticket1.GetType().Name);
Console.WriteLine(); // un salto de linea para separar

// ahora el de venta
miFabrica = new VentaFactory();
ITicket ticket2 = miFabrica.crearTicket();
miFabrica.Procesar();
Console.WriteLine("Ticket creado: " + ticket2.GetType().Name);
Console.WriteLine();

// por ultimo para los reclamos
miFabrica = new ReclamoFactory();
ITicket ticket3 = miFabrica.crearTicket();
miFabrica.Procesar();
Console.WriteLine("Ticket creado: " + ticket3.GetType().Name);

Console.ReadLine();