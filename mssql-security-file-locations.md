# MS SQL Server Security File Locations in Docker Containers

## Overview

This document outlines where security-related information is stored in the file system of MS SQL Server Docker containers. Understanding these locations is crucial for security auditing, backup strategies, and troubleshooting authentication issues.

## Container File System Structure

### Primary Security Directories

#### 1. `/var/opt/mssql/data/` - Master Database and Security Data
This is the most critical directory for security information:

```
/var/opt/mssql/data/
├── master.mdf          # Master database (contains logins, roles, permissions)
├── master.ldf          # Master database transaction log
├── tempdb.mdf          # Temporary database
├── tempdb.ldf          # Temporary database log
├── model.mdf           # Model database template
├── model.ldf           # Model database log
└── msdbdata.mdf        # MSDB database (jobs, alerts, operators)
```

**Security Information Stored:**
- SQL Server logins and passwords (hashed)
- Database users and roles
- Server-level permissions
- Security policies and configurations
- Certificate and key information

#### 2. `/var/opt/mssql/log/` - Security Audit Logs
Contains various log files that may contain security-related information:

```
/var/opt/mssql/log/
├── ERRORLOG            # Main error log (may contain auth failures)
├── ERRORLOG.1          # Previous error log
├── ERRORLOG.2          # Older error log
├── SQLAGENT.OUT        # SQL Server Agent log
└── *.trc               # SQL Server trace files
```

**Security Information Stored:**
- Authentication failures
- Login attempts
- Security policy violations
- Audit trail information

#### 3. `/var/opt/mssql/config/` - Configuration Files
Custom configuration files that may contain security settings:

```
/var/opt/mssql/config/
├── mssql.conf          # SQL Server configuration
├── *.key               # Encryption keys
├── *.crt               # Certificates
└── *.pem               # Certificate files
```

#### 4. `/var/opt/mssql/backup/` - Security-Related Backups
Database backups that contain security information:

```
/var/opt/mssql/backup/
├── master.bak          # Master database backup (contains all logins)
├── msdb.bak            # MSDB backup (contains jobs, operators)
└── *.bak               # Other database backups
```

## Docker Volume Mappings

In the current setup, these directories are mapped to host directories:

```yaml
volumes:
  - ./data/mssql/data:/var/opt/mssql/data      # Database files
  - ./data/mssql/log:/var/opt/mssql/log        # Log files
  - ./data/mssql/backup:/var/opt/mssql/backup  # Backup files
  - ./data/mssql/config:/var/opt/mssql/config  # Configuration files
```

## Security-Specific File Locations

### 1. Login and Authentication Data
- **Location**: `/var/opt/mssql/data/master.mdf`
- **Contains**: SQL Server logins, password hashes, authentication methods
- **Backup**: Always backup master database for login recovery

### 2. Database-Level Security
- **Location**: Individual database files in `/var/opt/mssql/data/`
- **Contains**: Database users, roles, permissions, schemas
- **Files**: `[DatabaseName].mdf` and `[DatabaseName].ldf`

### 3. SQL Server Agent Security
- **Location**: `/var/opt/mssql/data/msdbdata.mdf`
- **Contains**: Agent jobs, operators, alerts, credentials
- **Logs**: `/var/opt/mssql/log/SQLAGENT.OUT`

### 4. Encryption Keys and Certificates
- **Location**: `/var/opt/mssql/data/` (embedded in database files)
- **External**: `/var/opt/mssql/config/` (if using external certificates)
- **Contains**: Database encryption keys, TDE certificates, Always Encrypted keys

### 5. Audit Logs
- **Location**: `/var/opt/mssql/log/`
- **Files**: `ERRORLOG*`, trace files, audit files
- **Contains**: Security events, login attempts, permission changes

## Important Security Considerations

### 1. File Permissions
Ensure proper file permissions on host directories:
```bash
# Set appropriate permissions
chmod 700 ./data/mssql/data
chmod 700 ./data/mssql/log
chmod 700 ./data/mssql/backup
chmod 700 ./data/mssql/config
```

### 2. Backup Security
- Master database contains all login information
- MSDB database contains job credentials and operators
- Regular backups of these databases are essential for security recovery

### 3. Log File Security
- Error logs may contain sensitive information
- Implement log rotation and secure deletion
- Monitor log files for security events

### 4. Configuration Security
- Review configuration files for sensitive settings
- Secure certificate and key files
- Use environment variables for sensitive configuration

## Commands to Inspect Security Files

### 1. Check Database Files
```bash
# List database files
docker exec -it mssql-server ls -la /var/opt/mssql/data/

# Check file permissions
docker exec -it mssql-server ls -la /var/opt/mssql/data/*.mdf
```

### 2. View Security Logs
```bash
# View error log
docker exec -it mssql-server cat /var/opt/mssql/log/ERRORLOG

# View SQL Agent log
docker exec -it mssql-server cat /var/opt/mssql/log/SQLAGENT.OUT
```

### 3. Check Configuration
```bash
# List configuration files
docker exec -it mssql-server ls -la /var/opt/mssql/config/

# View SQL Server configuration
docker exec -it mssql-server cat /var/opt/mssql/config/mssql.conf
```

## Security Best Practices

1. **Regular Backups**: Always backup master and msdb databases
2. **File Permissions**: Restrict access to security-related directories
3. **Log Monitoring**: Implement log monitoring for security events
4. **Encryption**: Use TDE or Always Encrypted for sensitive data
5. **Audit**: Enable SQL Server audit features
6. **Updates**: Keep SQL Server and Docker images updated
7. **Network Security**: Use encrypted connections and proper firewall rules

## Recovery Procedures

### 1. Login Recovery
If logins are lost, restore from master database backup:
```sql
RESTORE DATABASE master FROM DISK = '/var/opt/mssql/backup/master.bak'
```

### 2. Configuration Recovery
Restore configuration files from backup or recreate from documentation.

### 3. Certificate Recovery
Restore certificate files from secure backup location.

## Conclusion

Security information in MS SQL Server Docker containers is primarily stored in:
- **Database files** (`/var/opt/mssql/data/`) - Core security data
- **Log files** (`/var/opt/mssql/log/`) - Security audit trail
- **Configuration files** (`/var/opt/mssql/config/`) - Security settings
- **Backup files** (`/var/opt/mssql/backup/`) - Security data backups

Understanding these locations is essential for maintaining security, performing audits, and implementing proper backup and recovery procedures.