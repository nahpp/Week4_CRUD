
IF DB_ID(N'PortugalLibraryDB') IS NULL
BEGIN
    CREATE DATABASE PortugalLibraryDB;
END;
GO

USE PortugalLibraryDB;
GO

IF OBJECT_ID(N'dbo.Books', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books
    (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(100) NOT NULL,
        Author NVARCHAR(100) NOT NULL,
        Rating INT NOT NULL,

        CONSTRAINT CK_Books_Rating
        CHECK (Rating BETWEEN 1 AND 5)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Books)
BEGIN
    INSERT INTO dbo.Books (Title, Author, Rating)
    VALUES
        (N'The Lantern Garden', N'M. Santos', 5),
        (N'Beyond the Harbor', N'A. Reyes', 4),
        (N'Paper Skies', N'J. Cruz', 3);
END;
GO

SELECT * FROM dbo.Books;
