USE FurnitureFactoryDB;
GO

SELECT * FROM Furniture;
GO

SELECT FurnitureName, Price, StockQuantity
FROM Furniture
WHERE StockQuantity < 10
ORDER BY StockQuantity ASC;
GO

SELECT FurnitureName, Price
FROM Furniture
WHERE Price BETWEEN 5000 AND 20000
ORDER BY Price DESC;
GO

SELECT FullName, Phone
FROM Customers
WHERE FullName LIKE N'И%';
GO

SELECT COUNT(*) AS FurnitureCount
FROM Furniture;
GO

SELECT SUM(StockQuantity) AS TotalStock
FROM Furniture;
GO

SELECT AVG(Price) AS AveragePrice
FROM Furniture;
GO

SELECT
    Orders.OrderID,
    Customers.FullName,
    Orders.OrderDate,
    Orders.OrderStatus
FROM Orders
INNER JOIN Customers ON Orders.CustomerID = Customers.CustomerID
ORDER BY Orders.OrderDate DESC;
GO

SELECT
    Customers.FullName,
    COUNT(Orders.OrderID) AS OrdersCount
FROM Customers
LEFT JOIN Orders ON Customers.CustomerID = Orders.CustomerID
GROUP BY Customers.FullName
ORDER BY OrdersCount DESC;
GO

SELECT
    OrderDetails.OrderID,
    Furniture.FurnitureName,
    OrderDetails.Quantity,
    OrderDetails.Price,
    OrderDetails.Quantity * OrderDetails.Price AS TotalPrice
FROM OrderDetails
INNER JOIN Furniture ON OrderDetails.FurnitureID = Furniture.FurnitureID
ORDER BY OrderDetails.OrderID;
GO

SELECT
    Deliveries.DeliveryID,
    Orders.OrderID,
    Customers.FullName,
    Deliveries.DeliveryAddress,
    Deliveries.DeliveryStatus,
    Deliveries.DeliveryCost
FROM Deliveries
INNER JOIN Orders ON Deliveries.OrderID = Orders.OrderID
INNER JOIN Customers ON Orders.CustomerID = Customers.CustomerID;
GO
