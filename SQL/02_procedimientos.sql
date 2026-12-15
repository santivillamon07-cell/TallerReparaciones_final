USE TallerReparaciones;
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Insertar
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(150),
    @Telefono NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono)
    VALUES (@Nombre, @CorreoElectronico, @Telefono);
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Consultar
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono
    FROM Usuarios;
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Actualizar
    @UsuarioID INT,
    @Nombre NVARCHAR(100),
    @CorreoElectronico NVARCHAR(150),
    @Telefono NVARCHAR(20)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono
    WHERE UsuarioID = @UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Eliminar
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios
    WHERE UsuarioID = @UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Insertar
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(150)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Consultar
AS
BEGIN
    SELECT TecnicoID, Nombre, Especialidad
    FROM Tecnicos;
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Actualizar
    @TecnicoID INT,
    @Nombre NVARCHAR(100),
    @Especialidad NVARCHAR(150)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Eliminar
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos
    WHERE TecnicoID = @TecnicoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Insertar
    @TipoEquipo NVARCHAR(100),
    @Modelo NVARCHAR(150),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Consultar
AS
BEGIN
    SELECT e.EquipoID, e.TipoEquipo, e.Modelo, e.UsuarioID, u.Nombre AS NombreUsuario
    FROM Equipos e
    INNER JOIN Usuarios u ON e.UsuarioID = u.UsuarioID;
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Actualizar
    @EquipoID INT,
    @TipoEquipo NVARCHAR(100),
    @Modelo NVARCHAR(150),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Eliminar
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos
    WHERE EquipoID = @EquipoID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Reparaciones_Insertar
    @EquipoID INT,
    @FechaSolicitud DATETIME,
    @Estado NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Reparaciones (EquipoID, FechaSolicitud, Estado)
    VALUES (@EquipoID, @FechaSolicitud, @Estado);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Reparaciones_Consultar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT r.ReparacionID, r.EquipoID, r.FechaSolicitud, r.Estado,
           CONCAT(e.TipoEquipo, N' - ', e.Modelo) AS NombreEquipo
    FROM dbo.Reparaciones r INNER JOIN dbo.Equipos e ON r.EquipoID = e.EquipoID
    ORDER BY r.ReparacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Reparaciones_Actualizar
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATETIME,
    @Estado NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Reparaciones
    SET EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Reparaciones_Eliminar
    @ReparacionID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Reparaciones WHERE ReparacionID = @ReparacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignaciones_Insertar
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Asignaciones (ReparacionID, TecnicoID, FechaAsignacion)
    VALUES (@ReparacionID, @TecnicoID, @FechaAsignacion);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignaciones_Consultar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.AsignacionID, a.ReparacionID, a.TecnicoID, a.FechaAsignacion, t.Nombre AS NombreTecnico
    FROM dbo.Asignaciones a INNER JOIN dbo.Tecnicos t ON a.TecnicoID = t.TecnicoID
    ORDER BY a.AsignacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignaciones_Actualizar
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Asignaciones
    SET ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Asignaciones_Eliminar
    @AsignacionID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Asignaciones WHERE AsignacionID = @AsignacionID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DetallesReparacion_Insertar
    @ReparacionID INT,
    @Descripcion NVARCHAR(400),
    @FechaInicio DATETIME,
    @FechaFin DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DetallesReparacion_Consultar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin
    FROM dbo.DetallesReparacion ORDER BY DetalleID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DetallesReparacion_Actualizar
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion NVARCHAR(400),
    @FechaInicio DATETIME,
    @FechaFin DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.DetallesReparacion
    SET ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_DetallesReparacion_Eliminar
    @DetalleID INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.DetallesReparacion WHERE DetalleID = @DetalleID;
END
GO

