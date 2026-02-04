USE ProjeDb;
GO

-- =====================
-- ACCOUNTS
-- =====================
CREATE TABLE Accounts (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User', -- Admin / User
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- =====================
-- CATEGORIES
-- =====================
CREATE TABLE Categories (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    ParentCategoryId INT NULL
);

-- =====================
-- PRODUCTS
-- =====================
CREATE TABLE Products (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    CategoryId INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

-- =====================
-- PRODUCT IMAGES
-- =====================
CREATE TABLE ProductImages (
    Id INT IDENTITY PRIMARY KEY,
    ProductId INT NOT NULL,
    ImageUrl NVARCHAR(255) NOT NULL,
    IsMain BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- =====================
-- CART
-- =====================
CREATE TABLE Cart (
    Id INT IDENTITY PRIMARY KEY,
    AccountId INT NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
);

-- =====================
-- CART ITEMS
-- =====================
CREATE TABLE CartItems (
    Id INT IDENTITY PRIMARY KEY,
    CartId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    FOREIGN KEY (CartId) REFERENCES Cart(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- =====================
-- ORDERS
-- =====================
CREATE TABLE Orders (
    Id INT IDENTITY PRIMARY KEY,
    AccountId INT NOT NULL,
    TotalPrice DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
);

-- =====================
-- ORDER ITEMS
-- =====================
CREATE TABLE OrderItems (
    Id INT IDENTITY PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- =====================
-- ADDRESSES
-- =====================
CREATE TABLE Addresses (
    Id INT IDENTITY PRIMARY KEY,
    AccountId INT NOT NULL,
    Title NVARCHAR(50) NOT NULL,
    City NVARCHAR(50) NOT NULL,
    District NVARCHAR(50) NOT NULL,
    FullAddress NVARCHAR(255) NOT NULL,
    FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
);

-- =====================
-- PAYMENTS
-- =====================
CREATE TABLE Payments (
    Id INT IDENTITY PRIMARY KEY,
    OrderId INT NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL,
    PaidAt DATETIME NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id)
);

-- =====================
-- CONTACT MESSAGES
-- =====================
CREATE TABLE ContactMessages (
    Id INT IDENTITY PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Subject NVARCHAR(150) NULL,
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    IsRead BIT NOT NULL DEFAULT 0
);
