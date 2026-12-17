USE FurnitureFactoryDB;
GO

-- 1. Создаем таблицу категорий мебели
CREATE TABLE FurnitureCategories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);
GO

INSERT INTO FurnitureCategories (CategoryName)
VALUES
(N'Столы'),
(N'Стулья'),
(N'Шкафы'),
(N'Кровати'),
(N'Комоды');
GO

-- 2. Создаем таблицу поставщиков
CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Address NVARCHAR(200)
);
GO

INSERT INTO Suppliers (SupplierName, Phone, Address)
VALUES
(N'ЛесПром', N'+7-900-111-00-11', N'Москва'),
(N'МебельСнаб', N'+7-900-222-00-22', N'Тверь'),
(N'ФурнитураПлюс', N'+7-900-333-00-33', N'Химки');
GO

-- 3. Добавляем связи в существующие таблицы
ALTER TABLE Furniture
ADD CategoryID INT NULL;

ALTER TABLE Materials
ADD SupplierID INT NULL;

ALTER TABLE Orders
ADD CreatedByUserID INT NULL;
GO

-- 4. Заполняем новые поля существующих записей
UPDATE Furniture
SET CategoryID =
    CASE FurnitureID
        WHEN 1 THEN 1
        WHEN 2 THEN 2
        WHEN 3 THEN 3
        WHEN 4 THEN 4
        ELSE 5
    END;

UPDATE Materials
SET SupplierID =
    CASE MaterialID
        WHEN 1 THEN 1
        WHEN 2 THEN 3
        WHEN 3 THEN 1
        WHEN 4 THEN 2
        WHEN 5 THEN 1
        WHEN 6 THEN 1
        ELSE 2
    END;

UPDATE Orders
SET CreatedByUserID = 1;
GO

-- 5. Добавляем внешние ключи
ALTER TABLE Furniture
ADD CONSTRAINT FK_Furniture_Categories
FOREIGN KEY (CategoryID)
REFERENCES FurnitureCategories(CategoryID);

ALTER TABLE Materials
ADD CONSTRAINT FK_Materials_Suppliers
FOREIGN KEY (SupplierID)
REFERENCES Suppliers(SupplierID);

ALTER TABLE Orders
ADD CONSTRAINT FK_Orders_Users
FOREIGN KEY (CreatedByUserID)
REFERENCES Users(UserID);
GO