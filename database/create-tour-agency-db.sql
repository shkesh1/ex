-- MS SQL Server DDL script for Tour Agency IS
IF DB_ID(N'TourAgencyDb') IS NULL
BEGIN
    CREATE DATABASE TourAgencyDb;
END
GO

USE TourAgencyDb;
GO

IF OBJECT_ID(N'dbo.BookingRequests', N'U') IS NOT NULL DROP TABLE dbo.BookingRequests;
IF OBJECT_ID(N'dbo.Tours', N'U') IS NOT NULL DROP TABLE dbo.Tours;
IF OBJECT_ID(N'dbo.Clients', N'U') IS NOT NULL DROP TABLE dbo.Clients;
IF OBJECT_ID(N'dbo.Managers', N'U') IS NOT NULL DROP TABLE dbo.Managers;
IF OBJECT_ID(N'dbo.Organizers', N'U') IS NOT NULL DROP TABLE dbo.Organizers;
IF OBJECT_ID(N'dbo.Countries', N'U') IS NOT NULL DROP TABLE dbo.Countries;
GO

CREATE TABLE dbo.Countries
(
    CountryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Countries PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    IsForeign BIT NOT NULL CONSTRAINT DF_Countries_IsForeign DEFAULT (0),
    CONSTRAINT UQ_Countries_Name UNIQUE (Name)
);
GO

CREATE TABLE dbo.Organizers
(
    OrganizerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Organizers PRIMARY KEY,
    Name NVARCHAR(180) NOT NULL,
    ContactPhone NVARCHAR(30) NULL,
    ContactEmail NVARCHAR(120) NULL,
    CONSTRAINT UQ_Organizers_Name UNIQUE (Name)
);
GO

CREATE TABLE dbo.Managers
(
    ManagerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Managers PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(30) NULL,
    Email NVARCHAR(120) NULL
);
GO

CREATE TABLE dbo.Clients
(
    ClientId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clients PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Age INT NOT NULL,
    PassportNumber NVARCHAR(30) NOT NULL,
    InternationalPassportNumber NVARCHAR(30) NULL,
    CONSTRAINT CHK_Clients_Age CHECK (Age >= 0 AND Age <= 120)
);
GO

CREATE TABLE dbo.Tours
(
    TourId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tours PRIMARY KEY,
    TourName NVARCHAR(200) NOT NULL,
    CountryId INT NOT NULL,
    OrganizerId INT NOT NULL,
    ManagerId INT NOT NULL,
    StartDate DATE NOT NULL,
    Capacity INT NOT NULL,
    CONSTRAINT FK_Tours_Countries FOREIGN KEY (CountryId) REFERENCES dbo.Countries(CountryId),
    CONSTRAINT FK_Tours_Organizers FOREIGN KEY (OrganizerId) REFERENCES dbo.Organizers(OrganizerId),
    CONSTRAINT FK_Tours_Managers FOREIGN KEY (ManagerId) REFERENCES dbo.Managers(ManagerId),
    CONSTRAINT CHK_Tours_Capacity CHECK (Capacity > 0)
);
GO

CREATE TABLE dbo.BookingRequests
(
    BookingRequestId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BookingRequests PRIMARY KEY,
    TourId INT NOT NULL,
    ClientId INT NOT NULL,
    RequestedDate DATE NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_BookingRequests_CreatedAt DEFAULT (SYSUTCDATETIME()),
    Status NVARCHAR(20) NOT NULL,
    OrganizerComment NVARCHAR(500) NULL,
    CONSTRAINT FK_BookingRequests_Tours FOREIGN KEY (TourId) REFERENCES dbo.Tours(TourId),
    CONSTRAINT FK_BookingRequests_Clients FOREIGN KEY (ClientId) REFERENCES dbo.Clients(ClientId),
    CONSTRAINT CHK_BookingRequests_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected'))
);
GO

CREATE INDEX IX_Tours_CountryId ON dbo.Tours(CountryId);
CREATE INDEX IX_Tours_ManagerId ON dbo.Tours(ManagerId);
CREATE INDEX IX_BookingRequests_TourId ON dbo.BookingRequests(TourId);
CREATE INDEX IX_BookingRequests_Status ON dbo.BookingRequests(Status);
GO
