using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using TallerReparaciones.Models;
namespace TallerReparaciones.Logic;

public class TallerService(IConfiguration config)
{
    string Connection => config.GetConnectionString("Taller")!;

    public static async Task InitializeAsync(IConfiguration config, string root)
    {
        var b = new SqlConnectionStringBuilder(config.GetConnectionString("Taller"));
        b.InitialCatalog = "master";
        await using var c = new SqlConnection(b.ConnectionString);
        await c.OpenAsync();
        foreach (var file in new[] { "01_tablas.sql", "02_procedimientos.sql" })
        {
            var script = await File.ReadAllTextAsync(Path.Combine(root, "SQL", file));
            foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                await using var cmd = new SqlCommand(batch, c);
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }

    public static bool Valid(string tabla) => tabla is "Usuarios" or "Tecnicos" or "Equipos" or "Reparaciones" or "Asignaciones" or "DetallesReparacion";
    static string IdName(string t) => t switch
    {
        "Usuarios" => "UsuarioID", "Tecnicos" => "TecnicoID", "Equipos" => "EquipoID",
        "Reparaciones" => "ReparacionID", "Asignaciones" => "AsignacionID", "DetallesReparacion" => "DetalleID",
        _ => throw new ArgumentException("Tabla no válida.")
    };

    public async Task<List<Registro>> Listar(string t)
    {
        if (!Valid(t)) throw new ArgumentException("Tabla no válida.");
        await using var c = new SqlConnection(Connection);
        await c.OpenAsync();
        await using var cmd = new SqlCommand($"dbo.sp_{t}_Consultar", c) { CommandType = CommandType.StoredProcedure };
        await using var r = await cmd.ExecuteReaderAsync();
        var list = new List<Registro>();
        string S(string n) => Convert.ToString(r[n]) ?? "";
        int I(string n) => Convert.ToInt32(r[n]);
        DateTime? D(string n) => r[n] is DBNull ? null : Convert.ToDateTime(r[n]);
        while (await r.ReadAsync())
        {
            var x = new Registro { Id = I(IdName(t)) };
            switch (t)
            {
                case "Usuarios":
                    x.Nombre = S("Nombre"); x.CorreoElectronico = S("CorreoElectronico"); x.Telefono = S("Telefono"); break;
                case "Tecnicos":
                    x.Nombre = S("Nombre"); x.Especialidad = S("Especialidad"); break;
                case "Equipos":
                    x.TipoEquipo = S("TipoEquipo"); x.Modelo = S("Modelo"); x.UsuarioID = I("UsuarioID"); x.NombreUsuario = S("NombreUsuario"); break;
                case "Reparaciones":
                    x.EquipoID = I("EquipoID"); x.NombreEquipo = S("NombreEquipo"); x.FechaSolicitud = D("FechaSolicitud"); x.Estado = S("Estado"); break;
                case "Asignaciones":
                    x.ReparacionID = I("ReparacionID"); x.TecnicoID = I("TecnicoID"); x.NombreTecnico = S("NombreTecnico"); x.FechaAsignacion = D("FechaAsignacion"); break;
                case "DetallesReparacion":
                    x.ReparacionID = I("ReparacionID"); x.Descripcion = S("Descripcion"); x.FechaInicio = D("FechaInicio"); x.FechaFin = D("FechaFin"); break;
            }
            list.Add(x);
        }
        return list;
    }

    public async Task Guardar(string t, Registro x, bool eliminar = false)
    {
        if (!Valid(t)) throw new ArgumentException("Tabla no válida.");
        await using var c = new SqlConnection(Connection);
        await c.OpenAsync();
        string op = eliminar ? "Eliminar" : x.Id > 0 ? "Actualizar" : "Insertar";
        await using var cmd = new SqlCommand($"dbo.sp_{t}_{op}", c) { CommandType = CommandType.StoredProcedure };
        void P(string n, string? v, int size) => cmd.Parameters.Add("@" + n, SqlDbType.NVarChar, size).Value = (object?)v ?? DBNull.Value;
        void I(string n, int v) => cmd.Parameters.Add("@" + n, SqlDbType.Int).Value = v;
        void D(string n, DateTime? v) => cmd.Parameters.Add("@" + n, SqlDbType.DateTime).Value = (object?)v ?? DBNull.Value;
        if (x.Id > 0 || eliminar) I(IdName(t), x.Id);
        if (!eliminar)
        {
            switch (t)
            {
                case "Usuarios":
                    P("Nombre", x.Nombre, 100); P("CorreoElectronico", x.CorreoElectronico, 150); P("Telefono", x.Telefono, 20); break;
                case "Tecnicos":
                    P("Nombre", x.Nombre, 100); P("Especialidad", x.Especialidad, 150); break;
                case "Equipos":
                    P("TipoEquipo", x.TipoEquipo, 100); P("Modelo", x.Modelo, 150); I("UsuarioID", x.UsuarioID); break;
                case "Reparaciones":
                    I("EquipoID", x.EquipoID); D("FechaSolicitud", x.FechaSolicitud); P("Estado", x.Estado, 100); break;
                case "Asignaciones":
                    I("ReparacionID", x.ReparacionID); I("TecnicoID", x.TecnicoID); D("FechaAsignacion", x.FechaAsignacion); break;
                case "DetallesReparacion":
                    I("ReparacionID", x.ReparacionID); P("Descripcion", x.Descripcion, 400); D("FechaInicio", x.FechaInicio); D("FechaFin", x.FechaFin); break;
            }
        }
        await cmd.ExecuteNonQueryAsync();
    }
}
