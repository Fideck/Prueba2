using SistemaReservas.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaReservas.Services
{
    public class ReservaService
    {
        // Lista que guarda todas las reservas
        private readonly List<Reserva> _reservas = new List<Reserva>();
        private int _nextId = 1; // Para asignar ID único a cada reserva

        // Crear una nueva reserva
        public bool CrearReserva(int idMesa, string cliente, DateTime fecha, TimeSpan hora)
        {
            if (!MesaDisponible(idMesa, fecha, hora))
                return false;

            var reserva = new Reserva
            {
                Id = _nextId++,
                IdMesa = idMesa,
                Cliente = cliente,
                Fecha = fecha,
                Hora = hora
            };

            _reservas.Add(reserva);
            return true;
        }

        // Listar todas las reservas
        public List<Reserva> ListarReservas()
        {
            return _reservas;
        }

        // Verificar si la mesa está disponible en cierta fecha y hora
        public bool MesaDisponible(int idMesa, DateTime fecha, TimeSpan hora)
        {
            return !_reservas.Any(r => r.IdMesa == idMesa && r.Fecha.Date == fecha.Date && r.Hora == hora);
        }
    }
}