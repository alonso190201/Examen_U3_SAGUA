-- Crear base de datos
CREATE DATABASE TecnoMarketDB;
GO

USE TecnoMarketDB;
GO

-- Crear tabla Categorias
CREATE TABLE Categorias (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL
);
GO

-- Crear tabla Productos
CREATE TABLE Productos (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL,
    CategoriaId INT NOT NULL FOREIGN KEY REFERENCES Categorias(Id)
);
GO

-- Insertar datos de ejemplo en Categorias
INSERT INTO Categorias (Nombre) VALUES 
('Computadoras'),
('Telefonos'),
('Accesorios'),
('Monitores');
GO

-- Insertar datos de ejemplo en Productos
INSERT INTO Productos (Nombre, Precio, Stock, CategoriaId) VALUES 
('Laptop Dell Inspiron', 1500.00, 10, 1),
('iPhone 15', 1200.00, 5, 2),
('Mouse Logitech', 25.00, 50, 3),
('Monitor Samsung 27"', 300.00, 8, 4),
('Teclado Mecánico', 80.00, 0, 3);
GO

-- Stored Procedures
CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SELECT Id, Nombre FROM Categorias;
END
GO

CREATE PROCEDURE sp_ListarProductos
AS
BEGIN
    SELECT 
        p.Id,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.CategoriaId,
        c.Nombre AS CategoriaNombre
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id;
END
GO

CREATE PROCEDURE sp_RegistrarProducto
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(18,2),
    @Stock INT,
    @CategoriaId INT
AS
BEGIN
    INSERT INTO Productos (Nombre, Precio, Stock, CategoriaId)
    VALUES (@Nombre, @Precio, @Stock, @CategoriaId);
END
GO

CREATE PROCEDURE sp_EditarProducto
    @Id INT,
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(18,2),
    @Stock INT,
    @CategoriaId INT
AS
BEGIN
    UPDATE Productos
    SET Nombre = @Nombre,
        Precio = @Precio,
        Stock = @Stock,
        CategoriaId = @CategoriaId
    WHERE Id = @Id;
END
GO

CREATE PROCEDURE sp_EliminarProducto
    @Id INT
AS
BEGIN
    DELETE FROM Productos WHERE Id = @Id;
END
GO

CREATE PROCEDURE sp_BuscarProductosPorNombre
    @Nombre NVARCHAR(100)
AS
BEGIN
    SELECT 
        p.Id,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.CategoriaId,
        c.Nombre AS CategoriaNombre
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.Nombre LIKE '%' + @Nombre + '%';
END
GO

CREATE PROCEDURE sp_ListarProductosAgotados
AS
BEGIN
    SELECT 
        p.Id,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.CategoriaId,
        c.Nombre AS CategoriaNombre
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.Stock = 0;
END
GO

CREATE PROCEDURE sp_ListarProductosPorCategoria
    @CategoriaId INT
AS
BEGIN
    SELECT 
        p.Id,
        p.Nombre,
        p.Precio,
        p.Stock,
        p.CategoriaId,
        c.Nombre AS CategoriaNombre
    FROM Productos p
    INNER JOIN Categorias c ON p.CategoriaId = c.Id
    WHERE p.CategoriaId = @CategoriaId;
END
GO
