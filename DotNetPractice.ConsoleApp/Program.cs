using Microsoft.Data.SqlClient;
using System.Data;

Console.WriteLine("Hello, World!");
Console.ReadKey(); // Waits for a key press before closing the console window

Console.Write("Enter your name: ");   // prompt on same line
string name = Console.ReadLine()!;
Console.WriteLine("Hello, " + name); // new line after greeting

Console.ReadKey();