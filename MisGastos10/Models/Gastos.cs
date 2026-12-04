using SQLite;


namespace MisGastos10.Models;

[Table("Gastos")]
public class Gasto
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(200)]
    public string Descripcion { get; set; } = string.Empty;

    [NotNull]
    public decimal Monto { get; set; }

    [NotNull, MaxLength(50)]
    public string Categoria { get; set; } = string.Empty;

    [NotNull]
    public DateTime Fecha { get; set; } = DateTime.Today;

    // Constructor sin parámetros (requerido por SQLite)
    public Gasto() { }

    // Constructor con parámetros (uso del equipo)
    public Gasto(string descripcion, decimal monto, string categoria, DateTime fecha)
    {
        Descripcion = descripcion;
        Monto = monto;
        Categoria = categoria;
        Fecha = fecha;
    }
}