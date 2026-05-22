CREATE TABLE TreeInventory (
    TreeID INT IDENTITY(1,1) PRIMARY KEY,
    SpeciesName NVARCHAR(100) NOT NULL,
    HealthStatus NVARCHAR(50) NOT NULL,
    Height DECIMAL(10, 2) NOT NULL,
    DatePlanted DATE NOT NULL
);

-- This line inserts a test tree so you can instantly see data pop up in your GridView!
INSERT INTO TreeInventory (SpeciesName, HealthStatus, Height, DatePlanted)
VALUES ('Mahogany', 'Healthy', 5.5, '2026-05-20');