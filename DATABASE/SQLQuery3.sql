CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);

-- This line creates your admin login credentials
INSERT INTO Users (Username, Password) 
VALUES ('admin', 'admin123');