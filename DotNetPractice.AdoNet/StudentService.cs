using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DotNetPractice.AdoNet
{
    public class StudentService
    {
        private SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Server=.;Database=DotNetPractice;Integrated Security=True;TrustServerCertificate=True;");

        // CREATE: add a new student.
        public void RegisterStudent(string no, string name, string classNo)
        {
            using SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);

            connection.Open();
            using SqlCommand command = new SqlCommand(
                @"INSERT INTO [dbo].[tbl_students] 
                ([No], [Name], [ClassNo]) 
                VALUES 
                (@no, @name, @classNo)", connection);
            command.Parameters.Add("@no", SqlDbType.NVarChar, 50).Value = no;
            command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
            command.Parameters.Add("@classNo", SqlDbType.NVarChar, 50).Value = classNo;
            command.ExecuteNonQuery();
            Console.WriteLine("Student registered successfully.");
            connection.Close();
        }

        // READ: display all students.
        public void ShowStudents()
        {
            using SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);

            connection.Open();
            using SqlCommand command = new SqlCommand(
                "SELECT [Id], [No], [Name], [ClassNo] FROM [dbo].[tbl_students] ORDER BY [Id]", connection);
            using SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);

            if (table.Rows.Count == 0)
            {
                Console.WriteLine("No students found.");

            }

            foreach (DataRow item in table.Rows)
            {
                Console.WriteLine($"Id: {item["Id"]} | No: {item["No"]} | Name: {item["Name"]} | ClassNo: {item["ClassNo"]}");
            }
            connection.Close();

        }

        // UPDATE: change a student using their Id.
        public void UpdateStudent(int id, string no, string name, string classNo)
        {
            using SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);

            connection.Open();
            using SqlCommand command = new SqlCommand(
                "UPDATE [dbo].[tbl_students] SET [No] = @no, [Name] = @name, [ClassNo] = @classNo WHERE [Id] = @id", connection);
            command.Parameters.Add("@no", SqlDbType.NVarChar, 50).Value = no;
            command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
            command.Parameters.Add("@classNo", SqlDbType.NVarChar, 50).Value = classNo;
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            int rows = command.ExecuteNonQuery();
            if (rows > 0)
            {
                Console.WriteLine("Student updated successfully.");

            }
            else
            {
                Console.WriteLine("Student not found.");
            }
            connection.Close();
        }

        // DELETE: remove a student only when they have no grades.
        public void DeleteStudent(int id)
        {
            using SqlConnection connection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);

            connection.Open();
            using SqlCommand command = new SqlCommand(@"DELETE FROM [dbo].[tbl_students]
                WHERE [Id] = @id AND NOT EXISTS
                (SELECT 1 FROM [dbo].[tbl_grades] WHERE [StudentId] = @id)", connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            int rows = command.ExecuteNonQuery();
            if (rows > 0)
            {
                Console.WriteLine("Student deleted successfully.");

            }
            else
            {
                Console.WriteLine("Student not found or has grades. Delete the student's grades first.");
            }
            connection.Close();
        }

    }
}
