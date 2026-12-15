namespace TallerReparaciones.Models;

public class Registro
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string CorreoElectronico { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Especialidad { get; set; } = "";
    public string TipoEquipo { get; set; } = "";
    public string Modelo { get; set; } = "";
    public int UsuarioID { get; set; }
    public string NombreUsuario { get; set; } = "";
    public int EquipoID { get; set; }
    public string NombreEquipo { get; set; } = "";
    public DateTime? FechaSolicitud { get; set; }
    public string Estado { get; set; } = "";
    public int ReparacionID { get; set; }
    public int TecnicoID { get; set; }
    public string NombreTecnico { get; set; } = "";
    public DateTime? FechaAsignacion { get; set; }
    public string Descripcion { get; set; } = "";
    public DateTime? FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
}

public class Pantalla
{
    public string Tabla { get; set; } = "Usuarios";
    public List<Registro> Filas { get; set; } = new();
    public List<Registro> Usuarios { get; set; } = new();
    public List<Registro> Equipos { get; set; } = new();
    public List<Registro> Reparaciones { get; set; } = new();
    public List<Registro> Tecnicos { get; set; } = new();
    public Registro Edicion { get; set; } = new();
}
