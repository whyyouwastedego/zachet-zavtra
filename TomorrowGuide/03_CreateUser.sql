-- Выполнить в SSMS после Database/Database.sql.
-- Существующая учётка factory станет Admin; новую создаём с ролью User.
-- Не запускает пересоздание базы и не удаляет данные.
USE FurnitureFactoryDB;
GO

IF COL_LENGTH('dbo.Users', 'Role') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD [Role] NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Users_Role DEFAULT N'User';
END;
GO

-- Существующий логин factory назначаем администратором.
UPDATE dbo.Users SET [Role] = N'Admin' WHERE Login = N'factory';
GO

-- Логин и пароль ниже исключительно учебные. Можешь заменить их.
-- Используй ASCII (латиница/цифры): C# хеширует пароль в UTF-8.
DECLARE @Login NVARCHAR(50) = N'user';
DECLARE @Password VARCHAR(128) = 'user1234';

-- SQL вычисляет такой же SHA-256 в нижнем регистре, как Database.cs.
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Login = @Login)
BEGIN
    INSERT INTO dbo.Users (FullName, Login, PasswordHash, [Role])
    VALUES (
        N'Тестовый пользователь',
        @Login,
        LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Password), 2)),
        N'User'
    );
END;
GO

-- Проверка: должны быть factory / Admin и user / User.
SELECT UserID, FullName, Login, [Role] FROM dbo.Users;
