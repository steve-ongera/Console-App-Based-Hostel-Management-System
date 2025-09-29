# Hostel Management System

A console-based application for managing student hostel allocations with PostgreSQL database integration.

## Overview

This C# application allows administrators to allocate students to hostels and store the information in a PostgreSQL database. It demonstrates database connectivity, parameterized queries, and CRUD operations.

## Features

- **Student Registration**: Capture student names for hostel allocation
- **Hostel Selection**: Choose from available hostels (Chui, Simba, Ndovu)
- **Database Persistence**: Store allocations in PostgreSQL
- **Parameterized Queries**: Secure SQL execution preventing injection attacks
- **Real-time Feedback**: Confirmation messages for successful operations

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (6.0 or higher)
- [PostgreSQL](https://www.postgresql.org/download/) (12.0 or higher)
- [Npgsql](https://www.npgsql.org/) NuGet package

## Installation

1. Clone or download this repository

```bash
cd hostel-management-system
```

2. Install the Npgsql package

```bash
dotnet add package Npgsql
```

3. Set up the PostgreSQL database

## Database Setup

Create the database and table:

```sql
CREATE DATABASE hostel_system;

\c hostel_system

CREATE TABLE hostel_allocations (
    id SERIAL PRIMARY KEY,
    student_name VARCHAR(100) NOT NULL,
    hostel_name VARCHAR(50) NOT NULL,
    allocated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

## Configuration

Update the connection string in `Program.cs` with your database credentials:

```csharp
string connString = "Host=localhost;Port=5432;Username=your_username;Password=your_password;Database=hostel_system";
```

### Connection String Parameters

| Parameter | Description | Example |
|-----------|-------------|---------|
| Host | Database server address | localhost |
| Port | PostgreSQL port | 5432 |
| Username | Database user | postgres |
| Password | User password | your_password |
| Database | Database name | hostel_system |

## Usage

Run the application:

```bash
dotnet run
```

Follow the prompts:
1. Enter student name
2. Select hostel (1-3)
3. Confirm allocation

## Available Hostels

1. **Chui** - Lion Hostel
2. **Simba** - Lion Hostel
3. **Ndovu** - Elephant Hostel

## Sample Output

```
=== Hostel Management System ===
Enter student name: Jane Doe
Choose a hostel: 1. Chui  2. Simba  3. Ndovu
Enter choice (1-3): 2
✅ Student 'Jane Doe' successfully allocated to hostel 'Simba'.
```

## Code Structure

```
Program.cs          # Main application with database operations
```

## Key Concepts Demonstrated

- PostgreSQL database connectivity using Npgsql
- Parameterized SQL queries
- `using` statement for proper resource disposal
- Switch expressions (C# 8.0+)
- Error handling and validation
- Database INSERT operations
- Connection string management

## Security Features

- **Parameterized Queries**: Prevents SQL injection attacks
- **Connection Disposal**: Automatic cleanup using `using` blocks

## Database Schema

```sql
hostel_allocations
├── id (SERIAL PRIMARY KEY)
├── student_name (VARCHAR(100))
├── hostel_name (VARCHAR(50))
└── allocated_at (TIMESTAMP)
```

## Future Enhancements

- View all hostel allocations
- Update or delete allocations
- Check hostel capacity and availability
- Search students by name or hostel
- Export allocation reports
- Input validation and exception handling
- Configuration file for connection strings
- Logging system for operations

## Troubleshooting

### Common Issues

**Connection Failed**
- Verify PostgreSQL is running
- Check connection string credentials
- Ensure database and table exist

**Package Not Found**
```bash
dotnet restore
```

**Permission Denied**
- Verify database user has INSERT privileges

## Learning Resources

- [Npgsql Documentation](https://www.npgsql.org/doc/)
- [PostgreSQL Official Docs](https://www.postgresql.org/docs/)
- [C# Database Programming](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/database/)

## License

This project is available for educational purposes.

## Author

Steve Ongera 

## Version

1.0.0

---

⚠️ **Security Warning**: Never commit database credentials to version control. Use environment variables or configuration files with `.gitignore`.