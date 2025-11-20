public class Reserva
{
    public int Id { get; set; } // <-- agregado
    public int IdMesa { get; set; }
    public string Cliente { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
}
