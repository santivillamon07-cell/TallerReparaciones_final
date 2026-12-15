IF DB_ID(N'TallerReparaciones') IS NULL EXEC(N'CREATE DATABASE TallerReparaciones');
GO

USE TallerReparaciones;
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
CREATE TABLE Usuarios (
	UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(100) NOT NULL,
	CorreoElectronico NVARCHAR(150) NOT NULL,
	Telefono NVARCHAR(20)
);
GO

IF OBJECT_ID(N'dbo.Tecnicos', N'U') IS NULL
CREATE TABLE Tecnicos (
	TecnicoID INT IDENTITY(1,1) PRIMARY KEY,
	Nombre NVARCHAR(100) NOT NULL,
	Especialidad NVARCHAR(150) NOT NULL
);
GO

IF OBJECT_ID(N'dbo.Equipos', N'U') IS NULL
CREATE TABLE Equipos (
	EquipoID INT IDENTITY(1,1) PRIMARY KEY,
	TipoEquipo NVARCHAR(100) NOT NULL,
	Modelo NVARCHAR(150) NOT NULL,
	UsuarioID INT NOT NULL,
	CONSTRAINT FK_Equipos_Usuarios FOREIGN KEY (UsuarioID) REFERENCES Usuarios(UsuarioID)
);
GO

IF OBJECT_ID(N'dbo.Reparaciones', N'U') IS NULL
CREATE TABLE Reparaciones (
	ReparacionID INT IDENTITY(1,1) PRIMARY KEY,
	FechaSolicitud DATETIME NOT NULL,
	Estado NVARCHAR(100) NOT NULL,
	EquipoID INT NOT NULL,
	CONSTRAINT FK_Reparaciones_Equipos FOREIGN KEY (EquipoID) REFERENCES Equipos(EquipoID)
);
GO

IF OBJECT_ID(N'dbo.Asignaciones', N'U') IS NULL
CREATE TABLE Asignaciones (
	AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
	ReparacionID INT NOT NULL,
	TecnicoID INT NOT NULL,
	FechaAsignacion DATETIME NOT NULL,
	CONSTRAINT FK_Asignaciones_Reparaciones FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID),
	CONSTRAINT FK_Asignaciones_Tecnicos FOREIGN KEY (TecnicoID) REFERENCES Tecnicos(TecnicoID)
);
GO

IF OBJECT_ID(N'dbo.DetallesReparacion', N'U') IS NULL
CREATE TABLE DetallesReparacion (
	DetalleID INT IDENTITY(1,1) PRIMARY KEY,
	ReparacionID INT NOT NULL,
	Descripcion NVARCHAR(400) NOT NULL,
	FechaInicio DATETIME NOT NULL,
	FechaFin DATETIME,
	CONSTRAINT FK_DetallesReparacion_Reparaciones FOREIGN KEY (ReparacionID) REFERENCES Reparaciones(ReparacionID)
);
GO
	
	
