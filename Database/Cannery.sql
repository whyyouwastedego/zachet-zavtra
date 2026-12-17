-- База данных консервного завода (SQL Server)
CREATE DATABASE CanneryDB;
GO
USE CanneryDB;
GO

CREATE TABLE Products (
    ProductID INT IDENTITY PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    ShelfLifeMonths INT NOT NULL
);

CREATE TABLE Suppliers (
    SupplierID INT IDENTITY PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20)
);

CREATE TABLE RawMaterials (
    MaterialID INT IDENTITY PRIMARY KEY,
    MaterialName NVARCHAR(100) NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    Stock DECIMAL(10,2) NOT NULL DEFAULT 0,
    SupplierID INT NOT NULL REFERENCES Suppliers(SupplierID)
);

CREATE TABLE Employees (
    EmployeeID INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Position NVARCHAR(60) NOT NULL
);

CREATE TABLE ProductionBatches (
    BatchID INT IDENTITY PRIMARY KEY,
    ProductID INT NOT NULL REFERENCES Products(ProductID),
    EmployeeID INT NOT NULL REFERENCES Employees(EmployeeID),
    ProductionDate DATE NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0)
);

CREATE TABLE BatchMaterials (
    BatchID INT NOT NULL REFERENCES ProductionBatches(BatchID),
    MaterialID INT NOT NULL REFERENCES RawMaterials(MaterialID),
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount > 0),
    PRIMARY KEY (BatchID, MaterialID)
);

INSERT INTO Products (ProductName, Unit, ShelfLifeMonths) VALUES
(N'Тушёнка говяжья', N'банка', 36),
(N'Кукуруза консервированная', N'банка', 24),
(N'Огурцы маринованные', N'банка', 18);

INSERT INTO Suppliers (SupplierName, Phone) VALUES
(N'АгроПоставка', N'+7-900-111-22-33'),
(N'ОвощТорг', N'+7-900-222-33-44');

INSERT INTO RawMaterials (MaterialName, Unit, Stock, SupplierID) VALUES
(N'Говядина', N'кг', 500, 1),
(N'Кукуруза', N'кг', 300, 2),
(N'Огурцы', N'кг', 250, 2),
(N'Жестяная банка', N'шт', 2000, 1),
(N'Соль', N'кг', 100, 1);

INSERT INTO Employees (FullName, Position) VALUES
(N'Иванов Сергей', N'Начальник смены'),
(N'Петров Алексей', N'Оператор линии'),
(N'Сидорова Анна', N'Технолог');

INSERT INTO ProductionBatches (ProductID, EmployeeID, ProductionDate, Quantity) VALUES
(1, 1, '2026-12-10', 500),
(2, 2, '2026-12-11', 350),
(3, 3, '2026-12-12', 400);

INSERT INTO BatchMaterials (BatchID, MaterialID, Amount) VALUES
(1, 1, 200), (1, 4, 500), (1, 5, 5),
(2, 2, 150), (2, 4, 350), (2, 5, 3),
(3, 3, 180), (3, 4, 400), (3, 5, 4);

-- Пример просмотра выпущенной продукции
SELECT p.ProductName, b.ProductionDate, b.Quantity, e.FullName
FROM ProductionBatches b
JOIN Products p ON p.ProductID = b.ProductID
JOIN Employees e ON e.EmployeeID = b.EmployeeID;
