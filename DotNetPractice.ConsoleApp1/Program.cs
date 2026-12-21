using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Dapper CRUD");

        SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "DotNetPractice", // database name
            UserID = "sa",
            Password = "thk123",
            TrustServerCertificate = true,
        };

        //using (IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
        //{
        //    var lst = db.Query<StudentDto>("Select * from Students").ToList();

        //    foreach (var item in lst)
        //    {
        //        Console.WriteLine($"Id: {item.Id} | No: {item.No} | Name: {item.Name} | ClassNo: {item.ClassNo}");
        //    }
        //}

        // READ 
        using IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
        db.Open();
        var lst = db.Query<StudentDto>("Select * from Students").ToList(); // table name is Students

        foreach (var item in lst)
        {
            Console.WriteLine($" Id: {item.Id} | Name: {item.Name} | Email: {item.Email}");
        }

        // CREATE 
        using IDbConnection db1 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
        db1.Open();
        var result1 = db1.Execute("INSERT INTO [dbo].[Students] ([Name], [Email]) VALUES (@Name, @Email)", new
        {
            Name = "John Doe",
            Email = "john.doe@example.com"
        });
        Console.WriteLine($"Rows affected from insertion: {result1}");

        // DELETE 
        using IDbConnection db2 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
        db2.Open();

        int result2 = db2.Execute("DELETE FROM [dbo].[Students] WHERE [Id] > @Id", new { Id = 10 }); // use @ to avoid SQL injection attack
        Console.WriteLine($"Rows affected from deletion: {result2}");

        // UPDATE
        using IDbConnection db3 = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
        db3.Open();
        int result3 = db3.Execute("UPDATE [dbo].[Students] SET [Name] = @Name, [Email] = @Email WHERE [Id] = @Id", new
        {
            Id = 4,
            Name = "Ko Aung",
            Email = "aung@gmail.com"
        });
        Console.WriteLine($"Rows affected from update: {result3}");
    }
}

public class StudentDto
{
    public int Id { get; set; }

    public string Name { get; set; } = ""; // use "" -> to avoid null reference exception

    public string Email { get; set; } = "";
}