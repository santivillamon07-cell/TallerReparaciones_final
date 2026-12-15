using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlTypes;
using TallerReparaciones.Models;
using TallerReparaciones.Logic;
using Microsoft.Data.SqlClient;
namespace TallerReparaciones.Controllers;

[Authorize]
public class HomeController(TallerService service, IConfiguration config) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Usuarios = (await service.Listar("Usuarios")).Count;
        ViewBag.Tecnicos = (await service.Listar("Tecnicos")).Count;
        ViewBag.Equipos = (await service.Listar("Equipos")).Count;
        ViewBag.Reparaciones = (await service.Listar("Reparaciones")).Count;
        ViewBag.Asignaciones = (await service.Listar("Asignaciones")).Count;
        ViewBag.DetallesReparacion = (await service.Listar("DetallesReparacion")).Count;
        return View();
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login() => View();

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Login(string usuario, string clave)
    {
        if (usuario == config["Login:Usuario"] && clave == config["Login:Clave"])
        {
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, usuario) }, CookieAuthenticationDefaults.AuthenticationScheme)));
            return RedirectToAction("Index");
        }
        ViewBag.Error = "Usuario o contraseña incorrectos.";
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }

    public async Task<IActionResult> Mantenimiento(string tabla = "Usuarios", int id = 0)
    {
        if (!TallerService.Valid(tabla)) return NotFound();
        var filas = await service.Listar(tabla);
        var pantalla = new Pantalla { Tabla = tabla, Filas = filas, Edicion = filas.FirstOrDefault(x => x.Id == id) ?? new() };
        if (tabla == "Equipos") pantalla.Usuarios = await service.Listar("Usuarios");
        if (tabla == "Reparaciones") pantalla.Equipos = await service.Listar("Equipos");
        if (tabla is "Asignaciones" or "DetallesReparacion") pantalla.Reparaciones = await service.Listar("Reparaciones");
        if (tabla == "Asignaciones") pantalla.Tecnicos = await service.Listar("Tecnicos");
        return View(pantalla);
    }

    [HttpPost]
    public async Task<IActionResult> Guardar(string tabla, Registro x)
    {
        if (!TallerService.Valid(tabla)) return NotFound();
        bool V(string? s, int n) => !string.IsNullOrWhiteSpace(s) && s.Length <= n;
        bool D(DateTime? d) => d.HasValue && d.Value >= SqlDateTime.MinValue.Value && d.Value <= SqlDateTime.MaxValue.Value;
        bool FechaFinValida() => !ModelState.Any(e => (e.Key == "FechaFin" || e.Key.EndsWith(".FechaFin", StringComparison.OrdinalIgnoreCase)) && e.Value.Errors.Count > 0)
            && (!x.FechaFin.HasValue || (D(x.FechaFin) && x.FechaInicio.HasValue && x.FechaFin.Value >= x.FechaInicio.Value));
        bool valid = x.Id >= 0 && (tabla switch
        {
            "Usuarios" => V(x.Nombre, 100) && V(x.CorreoElectronico, 150) && new EmailAddressAttribute().IsValid(x.CorreoElectronico) && (x.Telefono?.Length ?? 0) <= 20,
            "Tecnicos" => V(x.Nombre, 100) && V(x.Especialidad, 150),
            "Equipos" => V(x.TipoEquipo, 100) && V(x.Modelo, 150) && x.UsuarioID > 0,
            "Reparaciones" => x.EquipoID > 0 && D(x.FechaSolicitud) && V(x.Estado, 100),
            "Asignaciones" => x.ReparacionID > 0 && x.TecnicoID > 0 && D(x.FechaAsignacion),
            "DetallesReparacion" => x.ReparacionID > 0 && V(x.Descripcion, 400) && D(x.FechaInicio) && FechaFinValida(),
            _ => false
        });
        if (!valid)
        {
            TempData["Error"] = "Revise los campos obligatorios, las relaciones y las fechas. La fecha de fin no puede ser anterior a la de inicio.";
            return RedirectToAction("Mantenimiento", new { tabla, id = x.Id });
        }
        try
        {
            await service.Guardar(tabla, x);
            TempData["Mensaje"] = "Registro guardado correctamente.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "No se pudo guardar. Revise los datos y las relaciones.";
            return RedirectToAction("Mantenimiento", new { tabla, id = x.Id });
        }
        return RedirectToAction("Mantenimiento", new { tabla });
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(string tabla, int id)
    {
        if (!TallerService.Valid(tabla) || id <= 0) return BadRequest();
        try
        {
            await service.Guardar(tabla, new Registro { Id = id }, true);
            TempData["Mensaje"] = "Registro eliminado.";
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            TempData["Error"] = "No se puede eliminar un registro relacionado con otros datos. Elimine primero los registros dependientes.";
        }
        catch (SqlException)
        {
            TempData["Error"] = "No se pudo eliminar el registro.";
        }
        return RedirectToAction("Mantenimiento", new { tabla });
    }
}
