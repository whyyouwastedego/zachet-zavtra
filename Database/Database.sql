CREATE DATABASE FurnitureFactoryDB;
GO

USE FurnitureFactoryDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64) NOT NULL
);
GO

-- Тестовая учётная запись: логин factory, пароль 1234
INSERT INTO Users (FullName, Login, PasswordHash)
VALUES (N'Пользователь', N'factory', N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4');
GO

CREATE TABLE Furniture (
    FurnitureID INT IDENTITY(1,1) PRIMARY KEY,
    FurnitureName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300),
    Price DECIMAL(10,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Materials (
    MaterialID INT IDENTITY(1,1) PRIMARY KEY,
    FurnitureID INT NOT NULL,
    MaterialName NVARCHAR(100) NOT NULL,
    MaterialQuantity DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (FurnitureID) REFERENCES Furniture(FurnitureID)
);
GO

CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(200)
);
GO

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATE NOT NULL DEFAULT GETDATE(),
    OrderStatus NVARCHAR(50) NOT NULL DEFAULT N'Новый',
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);
GO

CREATE TABLE OrderDetails (
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    FurnitureID INT NOT NULL,
    Quantity INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (FurnitureID) REFERENCES Furniture(FurnitureID)
);
GO

CREATE TABLE Deliveries (
    DeliveryID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL UNIQUE,
    DeliveryAddress NVARCHAR(200) NOT NULL,
    DeliveryDate DATE,
    DeliveryStatus NVARCHAR(50) NOT NULL DEFAULT N'Ожидает отправки',
    DeliveryCost DECIMAL(10,2) NOT NULL DEFAULT 0,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);
GO

-- Примеры данных для мебельной фабрики

INSERT INTO Furniture (FurnitureName, Description, Price, StockQuantity)
VALUES
(N'Стол письменный', N'Деревянный письменный стол', 12500.00, 8),
(N'Стул офисный', N'Офисный стул с мягким сиденьем', 4800.00, 20),
(N'Шкаф двухдверный', N'Шкаф для одежды', 21900.00, 5),
(N'Кровать односпальная', N'Односпальная кровать из массива', 18500.00, 4),
(N'Комод', N'Комод с четырьмя выдвижными ящиками', 9900.00, 7);
GO

INSERT INTO Materials (FurnitureID, MaterialName, MaterialQuantity)
VALUES
(1, N'ЛДСП', 2.5),
(1, N'Металлическая фурнитура', 0.5),
(2, N'Металл', 1.8),
(2, N'Ткань', 1.2),
(3, N'ЛДСП', 4.0),
(4, N'Массив дерева', 3.5),
(5, N'ЛДСП', 2.0);
GO

INSERT INTO Customers (FullName, Phone, Address)
VALUES
(N'Иванов Иван Иванович', N'+7-900-111-22-33', N'Москва, ул. Лесная, д. 10'),
(N'Петрова Анна Сергеевна', N'+7-900-222-33-44', N'Москва, ул. Центральная, д. 15'),
(N'Сидоров Алексей Павлович', N'+7-900-333-44-55', N'Тверь, ул. Садовая, д. 7'),
(N'Кузнецова Мария Олеговна', N'+7-900-444-55-66', N'Химки, ул. Молодёжная, д. 3');
GO

INSERT INTO Orders (CustomerID, OrderDate, OrderStatus)
VALUES
(1, '2026-12-10', N'Выполнен'),
(2, '2026-12-12', N'В производстве'),
(3, '2026-12-14', N'Новый'),
(4, '2026-12-15', N'Передан в доставку');
GO

INSERT INTO OrderDetails (OrderID, FurnitureID, Quantity, Price)
VALUES
(1, 1, 1, 12500.00),
(1, 2, 2, 4800.00),
(2, 3, 1, 21900.00),
(3, 4, 1, 18500.00),
(4, 5, 2, 9900.00);
GO

INSERT INTO Deliveries (OrderID, DeliveryAddress, DeliveryDate, DeliveryStatus, DeliveryCost)
VALUES
(1, N'Москва, ул. Лесная, д. 10', '2026-12-11', N'Доставлено', 1200.00),
(2, N'Москва, ул. Центральная, д. 15', '2026-12-20', N'Ожидает отправки', 1500.00),
(3, N'Тверь, ул. Садовая, д. 7', NULL, N'Ожидает отправки', 1800.00),
(4, N'Химки, ул. Молодёжная, д. 3', '2026-12-18', N'В пути', 1000.00);
GO
