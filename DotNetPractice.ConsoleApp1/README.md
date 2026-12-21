DAPPER – SHORT NOTES

1.  What is Dapper?

-   Dapper is a Micro ORM for .NET.
-   It connects C# applications to databases.
-   It maps SQL results to C# objects.
-   You write SQL queries manually.

2.  Install Packages 
-   Dapper
-   Microsoft.Data.SqlClient

3.  Database Connection 
-   using IDbConnection db = new SqlConnection(connectionString); 
    db.Open();

4.  CRUD Operations

-   Create: Execute() + INSERT
-   Read:   Query()   + SELECT
-   Update: Execute() + UPDATE
-   Delete: Execute() + DELETE

5.  Important Methods

-   Query() – Get multiple records.
-   QueryFirstOrDefault() – Get one record or null.
-   Execute() – Insert, update, or delete.
-   ExecuteScalar() – Get a single value.

6.  SQL Parameters Use @Parameter to pass values safely and help prevent
    SQL injection.

Example: db.Execute( “DELETE FROM Students WHERE Id = @Id”, new { Id = 1
} );

7.  DTO DTO means Data Transfer Object. It transfers data between
    application layers.

8.  Summary

-   Dapper is built on ADO.NET.
-   SqlConnection connects to SQL Server.
-   Query() reads data.
-   Execute() modifies data.