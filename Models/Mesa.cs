namespace SistemaReservas.Models
{
    public class Mesa
    {
        public int Id { get; set; }
        public int Capacidad { get; set; }
        public bool Estado { get; set; } // false = libre, true = ocupada
    }
}
