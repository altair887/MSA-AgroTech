-- Initial database setup script
-- This script runs when the container starts for the first time

-- Create a sample database
CREATE DATABASE SampleDB;
GO

-- Create a sample user
USE SampleDB;
GO

CREATE LOGIN sampleuser WITH PASSWORD = 'SampleUser@123';
GO

CREATE USER sampleuser FOR LOGIN sampleuser;
GO

-- Grant permissions
ALTER SERVER ROLE sysadmin ADD MEMBER sampleuser;
GO

-- Create a sample table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME2 DEFAULT GETDATE()
);
GO

-- Insert sample data
INSERT INTO Users (Username, Email) VALUES 
('admin', 'admin@example.com'),
('user1', 'user1@example.com'),
('user2', 'user2@example.com');
GO

PRINT 'Database initialization completed successfully';
GO