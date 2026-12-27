-- =============================================
-- База данных магазина Android-техники "Azure"
-- Полностью готовый скрипт (создание + заполнение)
-- Выполнить в SQL Server Management Studio
-- =============================================

USE master;
GO

IF DB_ID(N'YP') IS NOT NULL
BEGIN
    PRINT N'База YP уже существует. Изменения не внесены.';
    SET NOEXEC ON;
END
GO

CREATE DATABASE YP;
GO

USE YP;
GO

-- ==================== Таблицы ====================

CREATE TABLE Roles (
    RoleID INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    LastName NVARCHAR(MAX) NOT NULL,
    FirstName NVARCHAR(MAX) NOT NULL,
    Patronymic NVARCHAR(MAX) NOT NULL,
    Login NVARCHAR(MAX) NOT NULL,
    RoleID INT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
);
GO

CREATE TABLE Category (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Subcategory (
    SubcategoryID INT IDENTITY(1,1) PRIMARY KEY,
    NameSubcategory NVARCHAR(MAX) NOT NULL,
    CategoryID INT NULL,
    CONSTRAINT FK_Subcategory_Category FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID)
);
GO

CREATE TABLE Manufacturers (
    ManufacturerID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(MAX) NOT NULL
);
GO

CREATE TABLE Products (
    ProductID INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerID INT NULL,
    Name NVARCHAR(MAX) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    ImagePath NVARCHAR(MAX) NULL,
    Composition NVARCHAR(MAX) NOT NULL,
    SubcategoryID INT NULL,
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerID) REFERENCES Manufacturers(ManufacturerID),
    CONSTRAINT FK_Products_Subcategory FOREIGN KEY (SubcategoryID) REFERENCES Subcategory(SubcategoryID)
);
GO

CREATE TABLE ProductStock (
    StockID INT IDENTITY(1,1) PRIMARY KEY,
    ProductID INT NULL,
    Size DECIMAL(5,1) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    Price DECIMAL(18,2) NULL,
    CONSTRAINT FK_ProductStock_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    DataOrder DATE NOT NULL,
    UserID INT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
GO

CREATE TABLE OrderItems (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NULL,
    StockID INT NULL,
    Size DECIMAL(5,1) NOT NULL,
    Count INT NOT NULL CHECK (Count > 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_ProductStock FOREIGN KEY (StockID) REFERENCES ProductStock(StockID)
);
GO

-- ==================== Представление View_1 ====================
-- CREATE VIEW должен быть первой инструкцией в пакете

CREATE VIEW View_1 AS
SELECT 
    m.Name AS ManufacturerName,
    p.Name AS ProductName,
    p.Composition,
    p.ImagePath,
    c.CategoryName,
    p.Description,
    MIN(CASE WHEN ps.Quantity > 0 THEN ps.Price END) AS Price,
    p.ProductID,
    SUM(ps.Quantity) AS TotalQuantity,
    CASE 
        WHEN SUM(ps.Quantity) > 0 THEN N'В наличии'
        ELSE N'Нет'
    END AS AvailabilityStatus,
    MIN(CASE WHEN ps.Quantity > 0 THEN ps.Price END) * 0.95 AS FinalPrice,
    STUFF((
        SELECT N', ' + CAST(CAST(ps2.Size AS INT) AS NVARCHAR(10)) + N' ГБ'
        FROM ProductStock ps2 
        WHERE ps2.ProductID = p.ProductID AND ps2.Quantity > 0
        FOR XML PATH('')
    ), 1, 2, '') AS SizeRange
FROM Products p
INNER JOIN Manufacturers m ON p.ManufacturerID = m.ManufacturerID
INNER JOIN Subcategory s ON p.SubcategoryID = s.SubcategoryID
INNER JOIN Category c ON s.CategoryID = c.CategoryID
LEFT JOIN ProductStock ps ON p.ProductID = ps.ProductID
GROUP BY 
    m.Name, p.Name, p.Composition, p.ImagePath, 
    c.CategoryName, p.Description, p.ProductID;
GO

-- ==================== Заполнение данными ====================

INSERT INTO Roles (RoleName) VALUES 
(N'Администратор'),
(N'Менеджер'),
(N'Клиент');
GO

INSERT INTO Users (LastName, FirstName, Patronymic, Login, RoleID) VALUES
(N'Иванов', N'Алексей', N'Сергеевич', N'admin', 1),
(N'Петрова', N'Мария', N'Ивановна', N'manager', 2),
(N'Сидоров', N'Дмитрий', N'Александрович', N'client1', 3),
(N'Козлова', N'Анна', N'Викторовна', N'client2', 3);
GO

INSERT INTO Category (CategoryName) VALUES
(N'Смартфоны'),
(N'Планшеты'),
(N'Аксессуары');
GO

INSERT INTO Subcategory (NameSubcategory, CategoryID) VALUES
(N'Флагманы', 1),
(N'Средний сегмент', 1),
(N'Бюджетные', 1),
(N'Планшеты 10-11"', 2),
(N'Планшеты 12"+', 2),
(N'Чехлы и защита', 3),
(N'Наушники и аудио', 3),
(N'Зарядные устройства', 3);
GO

INSERT INTO Manufacturers (Name) VALUES
(N'Samsung'),
(N'Xiaomi'),
(N'Google'),
(N'OnePlus'),
(N'Realme'),
(N'Nothing'),
(N'Poco'),
(N'Honor');
GO

INSERT INTO Products (ManufacturerID, Name, Description, ImagePath, Composition, SubcategoryID) VALUES
(1, N'Galaxy S24 Ultra', N'Флагманский смартфон с мощной камерой и стилусом S Pen', N'/Image/product_01.png', N'Snapdragon 8 Gen 3, 12 ГБ ОЗУ, AMOLED 6.8"', 1),
(1, N'Galaxy A55', N'Стильный смартфон среднего класса с отличной автономностью', N'/Image/product_02.png', N'Exynos 1480, 8 ГБ ОЗУ, Super AMOLED 6.6"', 2),
(2, N'Xiaomi 14T Pro', N'Мощный флагман с камерой Leica и быстрой зарядкой', N'/Image/product_03.png', N'Dimensity 9300+, 12 ГБ ОЗУ, AMOLED 6.67"', 1),
(2, N'Redmi Note 13 Pro', N'Лучший выбор в среднем сегменте с отличной камерой', N'/Image/product_04.png', N'Snapdragon 7s Gen 2, 8 ГБ ОЗУ, AMOLED 6.67"', 2),
(3, N'Pixel 9 Pro', N'Чистый Android и лучшая камера на рынке', N'/Image/product_05.png', N'Tensor G4, 16 ГБ ОЗУ, LTPO OLED 6.3"', 1),
(4, N'OnePlus 12', N'Флагман с очень быстрой зарядкой и плавным экраном', N'/Image/product_06.png', N'Snapdragon 8 Gen 3, 16 ГБ ОЗУ, AMOLED 6.82"', 1),
(5, N'Realme GT 6', N'Игровой смартфон с мощным железом и ярким экраном', N'/Image/product_07.png', N'Snapdragon 8s Gen 3, 12 ГБ ОЗУ, AMOLED 6.78"', 2),
(6, N'Nothing Phone (2a)', N'Уникальный дизайн Glyph Interface и чистый Android', N'/Image/product_08.png', N'Dimensity 7200 Pro, 8 ГБ ОЗУ, AMOLED 6.7"', 2),
(1, N'Galaxy Tab S9', N'Премиальный планшет с S Pen в комплекте', N'/Image/product_09.png', N'Snapdragon 8 Gen 2, 8 ГБ ОЗУ, Dynamic AMOLED 11"', 4),
(2, N'Xiaomi Pad 6', N'Отличный планшет для работы и развлечений', N'/Image/product_10.png', N'Snapdragon 870, 8 ГБ ОЗУ, LCD 11"', 4),
(1, N'Samsung Galaxy Buds3 Pro', N'Флагманские TWS-наушники с ANC', N'/Image/product_11.png', N'Bluetooth 5.4, ANC, до 30 часов с кейсом', 7),
(2, N'Xiaomi 120W HyperCharge', N'Оригинальное зарядное устройство 120 Вт', N'/Image/product_12.png', N'Выход 120 Вт, кабель в комплекте', 8);
GO

INSERT INTO ProductStock (ProductID, Size, Quantity, Price) VALUES
(1, 256, 12, 109990),
(1, 512, 8, 124990),
(1, 1024, 3, 149990),
(2, 128, 25, 34990),
(2, 256, 18, 39990),
(3, 256, 15, 59990),
(3, 512, 9, 67990),
(4, 128, 40, 27990),
(4, 256, 22, 31990),
(5, 128, 7, 89990),
(5, 256, 5, 99990),
(6, 256, 11, 74990),
(6, 512, 6, 84990),
(7, 256, 14, 44990),
(7, 512, 8, 49990),
(8, 128, 20, 32990),
(8, 256, 12, 36990),
(9, 128, 9, 69990),
(9, 256, 5, 79990),
(10, 128, 16, 29990),
(10, 256, 10, 34990),
(11, 1, 30, 19990),
(12, 1, 45, 3990);
GO

INSERT INTO Orders (DataOrder, UserID) VALUES
('2026-12-20', 3),
('2026-12-22', 4),
('2026-12-25', 3);
GO

INSERT INTO OrderItems (OrderID, StockID, Size, Count) VALUES
(1, 1, 256, 1),
(1, 22, 1, 1),
(2, 5, 256, 1),
(3, 8, 128, 1);
GO

PRINT N'База данных YP успешно создана и заполнена!';
GO

SET NOEXEC OFF;
GO
