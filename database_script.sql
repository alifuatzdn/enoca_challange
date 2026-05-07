CREATE TABLE [Carriers] (
    [CarrierId] int NOT NULL IDENTITY,
    [CarrierName] nvarchar(max) NOT NULL,
    [CarrierIsActive] bit NOT NULL,
    [CarrierPlusDesiCost] int NOT NULL,
    CONSTRAINT [PK_Carriers] PRIMARY KEY ([CarrierId])
);
GO


CREATE TABLE [CarrierConfigurations] (
    [CarrierConfigurationId] int NOT NULL IDENTITY,
    [CarrierId] int NOT NULL,
    [CarrierMaxDesi] int NOT NULL,
    [CarrierMinDesi] int NOT NULL,
    [CarrierCost] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_CarrierConfigurations] PRIMARY KEY ([CarrierConfigurationId]),
    CONSTRAINT [FK_CarrierConfigurations_Carriers_CarrierId] FOREIGN KEY ([CarrierId]) REFERENCES [Carriers] ([CarrierId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Orders] (
    [OrderId] int NOT NULL IDENTITY,
    [CarrierId] int NOT NULL,
    [OrderDesi] int NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    [OrderCarrierCost] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Carriers_CarrierId] FOREIGN KEY ([CarrierId]) REFERENCES [Carriers] ([CarrierId]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_CarrierConfigurations_CarrierId] ON [CarrierConfigurations] ([CarrierId]);
GO


CREATE INDEX [IX_Orders_CarrierId] ON [Orders] ([CarrierId]);
GO


