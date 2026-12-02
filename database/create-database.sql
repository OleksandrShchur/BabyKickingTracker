IF DB_ID(N'BabyKickingTracker') IS NULL
BEGIN
    CREATE DATABASE [BabyKickingTracker];
END;
GO

USE [BabyKickingTracker];
GO

IF OBJECT_ID(N'dbo.DeviceEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeviceEvents
    (
        Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DeviceEvents PRIMARY KEY,
        UserDeviceName NVARCHAR(200) NOT NULL,
        [DateTime] DATETIMEOFFSET(7) NOT NULL
    );
END;
GO
