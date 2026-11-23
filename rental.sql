IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF SCHEMA_ID(N'rental') IS NULL EXEC(N'CREATE SCHEMA [rental];');

CREATE TABLE [rental].[Customers] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([Id])
);

CREATE TABLE [rental].[Rentals] (
    [Id] int NOT NULL IDENTITY,
    [MovieId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [RentedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Rentals] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Rentals_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [rental].[Customers] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[Customers]'))
    SET IDENTITY_INSERT [rental].[Customers] ON;
INSERT INTO [rental].[Customers] ([Id], [Name])
VALUES (1, N'Amira'),
(2, N'Youssef');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[Customers]'))
    SET IDENTITY_INSERT [rental].[Customers] OFF;

CREATE INDEX [IX_Rentals_CustomerId] ON [rental].[Rentals] ([CustomerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261116134337_InitialRental', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[rental].[Customers]') AND [c].[name] = N'Name');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [rental].[Customers] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [rental].[Customers] ALTER COLUMN [Name] nvarchar(100) NOT NULL;

ALTER TABLE [rental].[Customers] ADD [Email] nvarchar(max) NULL;

ALTER TABLE [rental].[Customers] ADD [MembershipTypeId] int NOT NULL DEFAULT 1;

CREATE TABLE [rental].[MembershipTypes] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(50) NOT NULL,
    [DiscountPercent] int NOT NULL,
    CONSTRAINT [PK_MembershipTypes] PRIMARY KEY ([Id])
);

UPDATE [rental].[Customers] SET [Email] = NULL, [MembershipTypeId] = 2
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [rental].[Customers] SET [Email] = NULL, [MembershipTypeId] = 1
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DiscountPercent', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[MembershipTypes]'))
    SET IDENTITY_INSERT [rental].[MembershipTypes] ON;
INSERT INTO [rental].[MembershipTypes] ([Id], [DiscountPercent], [Name])
VALUES (1, 0, N'Standard'),
(2, 10, N'Premium'),
(3, 20, N'Gold');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DiscountPercent', N'Name') AND [object_id] = OBJECT_ID(N'[rental].[MembershipTypes]'))
    SET IDENTITY_INSERT [rental].[MembershipTypes] OFF;

CREATE INDEX [IX_Customers_MembershipTypeId] ON [rental].[Customers] ([MembershipTypeId]);

ALTER TABLE [rental].[Customers] ADD CONSTRAINT [FK_Customers_MembershipTypes_MembershipTypeId] FOREIGN KEY ([MembershipTypeId]) REFERENCES [rental].[MembershipTypes] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261116142607_AddMembershipTypes', N'10.0.15');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [rental].[Customers] DROP CONSTRAINT [FK_Customers_MembershipTypes_MembershipTypeId];

ALTER TABLE [rental].[Rentals] DROP CONSTRAINT [FK_Rentals_Customers_CustomerId];

UPDATE [rental].[Customers] SET [Email] = N'amal@example.com', [Name] = N'Amal Ben Salah'
WHERE [Id] = 1;
SELECT @@ROWCOUNT;


UPDATE [rental].[Customers] SET [Email] = N'youssef@example.com', [Name] = N'Youssef Trabelsi'
WHERE [Id] = 2;
SELECT @@ROWCOUNT;


ALTER TABLE [rental].[Customers] ADD CONSTRAINT [FK_Customers_MembershipTypes_MembershipTypeId] FOREIGN KEY ([MembershipTypeId]) REFERENCES [rental].[MembershipTypes] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [rental].[Rentals] ADD CONSTRAINT [FK_Rentals_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [rental].[Customers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261116214758_SeedRental', N'10.0.15');

COMMIT;
GO

