# Taller de reparaciones — seis mantenimientos

## Ejecución en Windows
Requisitos: SDK .NET 8, SQL Server Express LocalDB (instancia MSSQLLocalDB) y acceso a NuGet. Visual Studio con desarrollo ASP.NET y web es opcional.
1. Extraer todo el ZIP a una carpeta nueva. Conservar una copia del proyecto anterior.
2. Abrir TallerReparaciones.csproj en Visual Studio y pulsar F5 (o ejecutar EJECUTAR.bat).
3. Abrir http://localhost:5080 si el navegador no se abre automáticamente.
4. Usuario de demostración: admin / Contraseña: Taller2026!

Si ya tiene una base de datos en funcionamiento, conserve su cadena de conexión anterior (appsettings.json) si la había cambiado. La aplicación ejecuta 01_tablas.sql y 02_procedimientos.sql al iniciar. Crea las tablas faltantes y crea o actualiza los procedimientos; no borra datos. La cuenta de SQL debe tener permisos para estas operaciones. Se recomienda respaldar la base antes de actualizar. También se pueden ejecutar los scripts manualmente en SSMS en ese orden. Si la base ya existe con un esquema diferente, revise su compatibilidad.

## Arquitectura
- Models: Registro y Pantalla.
- Views: formularios Razor, HTML y CSS; menú y panel con seis módulos.
- Controllers: HomeController recibe solicitudes, valida campos, controla el inicio y cierre de sesión y delega operaciones.
- Logic: TallerService utiliza exclusivamente procedimientos almacenados parametrizados para consultar, insertar, actualizar y eliminar registros.
- SQL: seis tablas del esquema original, llaves primarias y foráneas, 24 procedimientos almacenados (cuatro por tabla).

| Tabla | Insertar | Consultar | Actualizar | Eliminar |
|---|---|---|---|---|
| Usuarios | Sí | Sí | Sí | Sí |
| Tecnicos | Sí | Sí | Sí | Sí |
| Equipos | Sí | Sí | Sí | Sí |
| Reparaciones | Sí | Sí | Sí | Sí |
| Asignaciones | Sí | Sí | Sí | Sí |
| DetallesReparacion | Sí | Sí | Sí | Sí |

Se conserva el diseño y la estructura de la base original. Se mantiene la corrección ReadAsync() del proyecto previo. Los formularios nuevos usan selectores de claves foráneas, fechas y validación de longitud. FechaFin puede quedar vacía o ser igual o posterior a FechaInicio. No se eliminan datos dependientes automáticamente.

## Pruebas sugeridas
1. Iniciar sesión; agregar un usuario y un técnico.
2. Agregar un equipo vinculado al usuario.
3. Agregar una reparación para ese equipo con fecha de solicitud y estado (ej. Pendiente).
4. Agregar una asignación vinculada a esa reparación y al técnico.
5. Agregar un detalle de reparación con descripción y fecha de inicio; dejar fecha de fin vacía.
6. Consultar los seis mantenimientos, modificar un campo de cada registro y comprobar los cambios. Actualizar el detalle con fecha de fin válida.
7. Intentar borrar la reparación mientras tenga asignaciones o detalles: debe bloquearse.
8. Eliminar primero detalles y asignaciones, después reparación, equipo, usuario y técnico. Confirmar que el panel actualiza los conteos.
9. Cerrar sesión y comprobar que no se puede acceder a páginas protegidas sin autenticarse.

## Entrega
Subir la carpeta actualizada al repositorio GitHub propio y copiar su enlace en Moodle. No incluir bin, obj ni .vs. El login utiliza una cuenta de demostración configurable, no autenticación de producción. No publicar contraseñas reales. No se ha publicado automáticamente.

## Verificación de esta actualización
Se revisó estáticamente el código y la correspondencia entre tablas, procedimientos, parámetros, vistas y formularios. El entorno de generación no dispone de .NET ni SQL Server; todavía se debe compilar y probar esta versión en Windows.
