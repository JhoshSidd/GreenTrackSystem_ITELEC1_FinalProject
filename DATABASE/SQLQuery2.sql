CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);

-- This line inserts a default admin account so you can test your login immediately!
INSERT INTO Users (Username, Password) 
VALUES ('admin', 'admin123');