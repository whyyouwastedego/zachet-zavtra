# FurnitureFactoryDB — ER-диаграмма

```mermaid
erDiagram
    USERS {
        int UserID PK
        nvarchar FullName
        nvarchar Login UK
        nvarchar PasswordHash
    }

    FURNITURE {
        int FurnitureID PK
        nvarchar FurnitureName
        nvarchar Description
        decimal Price
        int StockQuantity
    }

    MATERIALS {
        int MaterialID PK
        int FurnitureID FK
        nvarchar MaterialName
        decimal MaterialQuantity
    }

    CUSTOMERS {
        int CustomerID PK
        nvarchar FullName
        nvarchar Phone
        nvarchar Address
    }

    ORDERS {
        int OrderID PK
        int CustomerID FK
        date OrderDate
        nvarchar OrderStatus
    }

    ORDER_DETAILS {
        int OrderDetailID PK
        int OrderID FK
        int FurnitureID FK
        int Quantity
        decimal Price
    }

    DELIVERIES {
        int DeliveryID PK
        int OrderID FK, UK
        nvarchar DeliveryAddress
        date DeliveryDate
        nvarchar DeliveryStatus
        decimal DeliveryCost
    }

    FURNITURE ||--o{ MATERIALS : состоит_из
    CUSTOMERS ||--o{ ORDERS : оформляет
    ORDERS ||--|{ ORDER_DETAILS : содержит
    FURNITURE ||--o{ ORDER_DETAILS : входит_в
    ORDERS ||--o| DELIVERIES : имеет
```

**Обозначения:** PK — первичный ключ, FK — внешний ключ, UK — уникальное поле.

Таблица `USERS` хранит учётные записи для входа в приложение и не имеет внешних ключей в этой схеме.