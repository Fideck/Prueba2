using System.Collections.Generic;
using SistemaReservas.Models;

namespace SistemaReservas.Data
{
    public class Repositorio
    {
        public List<Mesa> Mesas { get; set; } = new List<Mesa>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public Repositorio()
        {
            Mesas.Add(new Mesa { Id = 1, Capacidad = 4, Estado = false });
            Mesas.Add(new Mesa { Id = 2, Capacidad = 2, Estado = false });
            Mesas.Add(new Mesa { Id = 3, Capacidad = 6, Estado = false });
        }
    }
}
