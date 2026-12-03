-- Run this once against the existing database before deploying the updated API.
-- Existing datetime2 values are treated as UTC because the previous API stored UTC values.
IF EXISTS
(
    SELECT 1
    FROM sys.columns c
    INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
    WHERE c.object_id = OBJECT_ID(N'dbo.DeviceEvents')
      AND c.name = N'DateTime'
      AND t.name IN (N'datetime2', N'datetime', N'smalldatetime')
)
BEGIN
    ALTER TABLE dbo.DeviceEvents
        ALTER COLUMN [DateTime] DATETIMEOFFSET(7) NOT NULL;
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.DeviceEvents')
      AND name = N'IX_DeviceEvents_UserDeviceName_DateTime'
)
BEGIN
    CREATE INDEX IX_DeviceEvents_UserDeviceName_DateTime
        ON dbo.DeviceEvents (UserDeviceName, [DateTime]);
END;
