-- =============================================
-- BASE DE DATOS STARLE INTERNET
-- Sistema de gestión de clientes de Internet
-- =============================================

CREATE DATABASE StarleInternet;
GO

USE StarleInternet;
GO
-- =============================================
-- TABLA: CLIENTES
-- =============================================

CREATE TABLE Clientes (
    ClienteID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Cedula NVARCHAR(20) NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(100) NULL,
    Direccion NVARCHAR(200) NOT NULL,
    FechaRegistro DATE NOT NULL DEFAULT GETDATE(),
    Estado BIT NOT NULL DEFAULT 1
);
GO