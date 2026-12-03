-- ============================================================================
-- BasitStock Inventory Management System (Lab 09)
-- Student: Abdul Basit (24-ST-022)
-- Database Setup & Seed Script for Microsoft SQL Server / LocalDB
-- ============================================================================

IF DB_ID(N'BasitInventoryDb') IS NULL
BEGIN
    CREATE DATABASE [BasitInventoryDb];
END
GO

USE [BasitInventoryDb];
GO

IF OBJECT_ID(N'dbo.InventoryItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[InventoryItems] (
        [Id]          INT             IDENTITY(1, 1) NOT NULL,
        [Sku]         NVARCHAR(30)    NOT NULL,
        [Title]       NVARCHAR(80)    NOT NULL,
        [Category]    NVARCHAR(50)    NOT NULL,
        [Description] NVARCHAR(300)   NOT NULL,
        [ImageUrl]    NVARCHAR(300)   NOT NULL,
        [Price]       DECIMAL(12, 2)  NOT NULL,
        [Quantity]    INT             NOT NULL,
        [Status]      NVARCHAR(40)    NOT NULL,
        [CreatedAt]   DATETIME2       NOT NULL CONSTRAINT [DF_InventoryItems_CreatedAt] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_InventoryItems] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_InventoryItems_Sku] UNIQUE ([Sku])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[InventoryItems])
BEGIN
    INSERT INTO [dbo].[InventoryItems]
        ([Sku], [Title], [Category], [Description], [ImageUrl], [Price], [Quantity], [Status])
    VALUES
        (N'BST-1001', N'ProBook 14 Developer Laptop', N'Laptops', N'14-inch matte IPS workstation with 16GB RAM and 512GB NVMe SSD.', N'/images/products/laptop.svg', 185000.00, 14, N'Active'),
        (N'BST-1002', N'KeyChron Tactile Mechanical Keyboard', N'Peripherals', N'Hot-swappable 75% wireless mechanical keyboard with aluminum frame.', N'/images/products/keyboard.svg', 19500.00, 26, N'Active'),
        (N'BST-1003', N'StudioView 27" QHD Monitor', N'Displays', N'27-inch 2560x1440 color-calibrated display with USB-C power delivery.', N'/images/products/monitor.svg', 72000.00, 4, N'Low Stock'),
        (N'BST-1004', N'AeroPulse ANC Headphones', N'Audio', N'Over-ear hybrid noise-cancelling studio headphones with 40h battery.', N'/images/products/headphones.svg', 24000.00, 0, N'Out of Stock'),
        (N'BST-1005', N'ErgoGlide Wireless Mouse', N'Peripherals', N'Ergonomic multi-device optical mouse with silent switches and USB-C.', N'/images/products/mouse.svg', 8500.00, 32, N'Active'),
        (N'BST-1006', N'ThunderDock 11-in-1 Hub', N'Accessories', N'Dual 4K HDMI, Gigabit Ethernet, SD card reader, and 100W PD hub.', N'/images/products/dock.svg', 12500.00, 9, N'Active');
END
GO
