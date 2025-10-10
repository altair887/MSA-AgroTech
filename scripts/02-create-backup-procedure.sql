-- Create backup procedure for automated backups
USE master;
GO

-- Create a stored procedure for database backups
CREATE OR ALTER PROCEDURE sp_BackupDatabase
    @DatabaseName NVARCHAR(128),
    @BackupPath NVARCHAR(260)
AS
BEGIN
    DECLARE @BackupFileName NVARCHAR(260)
    DECLARE @BackupCommand NVARCHAR(MAX)
    
    SET @BackupFileName = @BackupPath + '\' + @DatabaseName + '_' + 
                         FORMAT(GETDATE(), 'yyyyMMdd_HHmmss') + '.bak'
    
    SET @BackupCommand = 'BACKUP DATABASE [' + @DatabaseName + '] TO DISK = ''' + 
                        @BackupFileName + ''' WITH FORMAT, INIT, COMPRESSION'
    
    EXEC sp_executesql @BackupCommand
    
    PRINT 'Backup completed: ' + @BackupFileName
END
GO

-- Create a job to run daily backups (if SQL Server Agent is enabled)
IF EXISTS (SELECT * FROM sys.dm_server_services WHERE servicename LIKE '%SQL Server Agent%' AND status_desc = 'Running')
BEGIN
    EXEC msdb.dbo.sp_add_job
        @job_name = 'Daily Database Backup'
    
    EXEC msdb.dbo.sp_add_jobstep
        @job_name = 'Daily Database Backup',
        @step_name = 'Backup SampleDB',
        @command = 'EXEC sp_BackupDatabase @DatabaseName = ''SampleDB'', @BackupPath = ''/var/opt/mssql/backup'''
    
    EXEC msdb.dbo.sp_add_schedule
        @schedule_name = 'Daily at 2 AM',
        @freq_type = 4,
        @freq_interval = 1,
        @active_start_time = 020000
    
    EXEC msdb.dbo.sp_attach_schedule
        @job_name = 'Daily Database Backup',
        @schedule_name = 'Daily at 2 AM'
    
    EXEC msdb.dbo.sp_add_jobserver
        @job_name = 'Daily Database Backup'
END
GO

PRINT 'Backup procedures created successfully';
GO