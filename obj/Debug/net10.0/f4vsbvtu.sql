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
CREATE TABLE [Bookings] (
    [BookingId] int NOT NULL IDENTITY,
    [EventId] int NOT NULL,
    [VenueId] int NOT NULL,
    [BookingDate] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([BookingId])
);

CREATE TABLE [Clients] (
    [ClientId] int NOT NULL IDENTITY,
    [ReferenceNumber] nvarchar(max) NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [DateOfBirth] datetime2 NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [IDNumber] nvarchar(max) NOT NULL,
    [SpecialistId] int NOT NULL,
    CONSTRAINT [PK_Clients] PRIMARY KEY ([ClientId])
);

CREATE TABLE [Events] (
    [EventId] int NOT NULL IDENTITY,
    [EventName] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [ClientId] int NOT NULL,
    [EventTypeId] int NOT NULL,
    CONSTRAINT [PK_Events] PRIMARY KEY ([EventId])
);

CREATE TABLE [EventTypes] (
    [EventTypeId] int NOT NULL IDENTITY,
    [EventTypeName] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_EventTypes] PRIMARY KEY ([EventTypeId])
);

CREATE TABLE [Specialists] (
    [SpecialistId] int NOT NULL IDENTITY,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [PhoneNumber] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Specialists] PRIMARY KEY ([SpecialistId])
);

CREATE TABLE [Venues] (
    [VenueId] int NOT NULL IDENTITY,
    [VenueName] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NOT NULL,
    [Capacity] int NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_Venues] PRIMARY KEY ([VenueId])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315011126_InitialCreate', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Clients]') AND [c].[name] = N'ReferenceNumber');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Clients] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Clients] DROP COLUMN [ReferenceNumber];

EXEC sp_rename N'[Specialists].[PhoneNumber]', N'WorkNumber', 'COLUMN';

EXEC sp_rename N'[Specialists].[Email]', N'WorkEmail', 'COLUMN';

ALTER TABLE [Specialists] ADD [EmployeeCode] nvarchar(max) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315080401_UpdateSpecialistFields', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315080440_UpdateSpecialistModel', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Events] ADD [ReferenceNumber] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Events] ADD [SpecialistId] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315101331_AddReferenceNumberToEvent', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Events] ADD [VenueId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315102835_AddVenueToEvent', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[Bookings].[Status]', N'ReferenceNumber', 'COLUMN';

EXEC sp_rename N'[Bookings].[EventId]', N'SpecialistId', 'COLUMN';

EXEC sp_rename N'[Bookings].[BookingDate]', N'StartDate', 'COLUMN';

DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Bookings]') AND [c].[name] = N'VenueId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Bookings] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Bookings] ALTER COLUMN [VenueId] int NULL;

ALTER TABLE [Bookings] ADD [ClientId] int NOT NULL DEFAULT 0;

ALTER TABLE [Bookings] ADD [Description] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Bookings] ADD [EndDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';

ALTER TABLE [Bookings] ADD [EventTypeId] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315150136_UpdateBookingFormFields', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315162432_FixSpecialistFields', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Bookings] ADD [BookingName] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Bookings] ADD [Status] nvarchar(max) NOT NULL DEFAULT N'';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260318133315_AddBookingNameAndStatus', N'10.0.5');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260318134954_FixBookingCreate', N'10.0.5');

COMMIT;
GO

