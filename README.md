# MSSQL Server Docker Setup

This Docker Compose setup provides a complete MSSQL Server environment with local persistence for databases, user logins, and configuration.

## Features

- **MSSQL Server 2022** (latest version)
- **Local data persistence** for databases, logs, and backups
- **Automated initialization scripts** for database setup
- **Health checks** to ensure container is running properly
- **Optional Azure Data Studio** for database management
- **Custom configuration** support

## Quick Start

1. **Clone or download** this repository
2. **Set up environment variables**:
   ```bash
   cp .env.example .env
   # Edit .env file with your desired SA password
   ```
3. **Start the services**:
   ```bash
   docker-compose up -d
   ```
4. **Connect to MSSQL Server**:
   - **Host**: localhost
   - **Port**: 1433
   - **Username**: sa
   - **Password**: (value from .env file)

## Directory Structure

```
.
├── docker-compose.yml          # Main Docker Compose configuration
├── .env                        # Environment variables
├── README.md                   # This file
├── data/
│   └── mssql/
│       ├── data/              # Database files (.mdf, .ldf)
│       ├── log/               # SQL Server logs
│       ├── backup/            # Database backups
│       └── config/            # Custom configuration files
├── scripts/                    # Initialization scripts
│   ├── 01-init-database.sql   # Database and user setup
│   └── 02-create-backup-procedure.sql  # Backup procedures
└── data/azure-data-studio/     # Azure Data Studio data
```

## Configuration

### Environment Variables

Edit the `.env` file to customize your setup:

```env
# MSSQL Server Configuration
MSSQL_SA_PASSWORD=YourStrong@Passw0rd

# Optional: Custom configuration
MSSQL_MEMORY_LIMIT_MB=2048
MSSQL_AGENT_ENABLED=true
```

### Memory Configuration

The default memory limit is 2GB. Adjust `MSSQL_MEMORY_LIMIT_MB` in the `.env` file based on your system resources.

## Usage

### Starting the Services

```bash
# Start MSSQL Server only
docker-compose up -d mssql

# Start MSSQL Server with Azure Data Studio
docker-compose --profile tools up -d

# View logs
docker-compose logs -f mssql
```

### Connecting to the Database

#### Using sqlcmd (inside container)
```bash
docker exec -it mssql-server /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd'
```

#### Using Azure Data Studio
1. Start the Azure Data Studio container: `docker-compose --profile tools up -d`
2. Open browser to `http://localhost:8080`
3. Connect to `localhost:1433` with sa credentials

#### Using any SQL client
- **Server**: localhost,1433
- **Authentication**: SQL Server Authentication
- **Login**: sa
- **Password**: (value from .env file)

### Database Management

#### Creating a new database
```sql
CREATE DATABASE MyNewDatabase;
GO
```

#### Creating a new user
```sql
CREATE LOGIN newuser WITH PASSWORD = 'NewUser@123';
GO
USE MyNewDatabase;
GO
CREATE USER newuser FOR LOGIN newuser;
GO
```

### Backup and Restore

#### Manual backup
```sql
BACKUP DATABASE SampleDB TO DISK = '/var/opt/mssql/backup/SampleDB.bak';
GO
```

#### Restore from backup
```sql
RESTORE DATABASE SampleDB FROM DISK = '/var/opt/mssql/backup/SampleDB.bak';
GO
```

## Data Persistence

All data is stored in local directories:

- **`./data/mssql/data/`**: Database files (.mdf, .ldf)
- **`./data/mssql/log/`**: SQL Server error logs
- **`./data/mssql/backup/`**: Database backup files
- **`./data/mssql/config/`**: Custom configuration files

## Troubleshooting

### Container won't start
1. Check if port 1433 is already in use: `netstat -tulpn | grep 1433`
2. Verify the SA password meets complexity requirements
3. Check container logs: `docker-compose logs mssql`

### Connection issues
1. Ensure the container is running: `docker-compose ps`
2. Check if the health check is passing: `docker-compose ps`
3. Verify firewall settings allow port 1433

### Performance issues
1. Increase memory limit in `.env` file
2. Check available disk space in `./data/mssql/` directory
3. Monitor container resource usage: `docker stats mssql-server`

## Security Notes

- Change the default SA password immediately
- Use strong passwords that meet SQL Server requirements
- Consider using Windows Authentication for production
- Regularly backup your databases
- Keep the Docker image updated

## Stopping the Services

```bash
# Stop all services
docker-compose down

# Stop and remove volumes (WARNING: This will delete all data)
docker-compose down -v
```

## Support

For issues related to:
- **Docker Compose**: Check Docker and Docker Compose documentation
- **MSSQL Server**: Check Microsoft SQL Server documentation
- **Azure Data Studio**: Check Azure Data Studio documentation