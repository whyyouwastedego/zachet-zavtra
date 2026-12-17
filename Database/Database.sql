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