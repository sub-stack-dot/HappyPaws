using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace HappyPaws
    {
        public class Costomer
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int OrdersCompleted { get; set; }
            public string Contact { get; set; }

            private static string connectionString = "Data Source=Users.db;";

            public static void InitializeDatabase()
            {
                try
                {
                    using (var conn = new SqliteConnection(connectionString))
                    {
                        conn.Open();
                        string query = @"
                    CREATE TABLE IF NOT EXISTS Costomers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        OrdersCompleted INTEGER NOT NULL,
                        Contact TEXT NOT NULL
                    );";
                        using (var cmd = new SqliteCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database Initialization Error: {ex.Message}");
                }
            }

            public static List<Costomer> GetCostomers()
            {
                List<Costomer> costomers = new List<Costomer>();
                try
                {
                    using (var conn = new SqliteConnection(connectionString))
                    {
                        conn.Open();
                        string query = "SELECT * FROM Costomers";
                        using (var cmd = new SqliteCommand(query, conn))
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                costomers.Add(new Costomer
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    OrdersCompleted = reader.GetInt32(2),
                                    Contact = reader.GetString(3)
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
                return costomers;
            }

            public void Add()
            {
                try
                {
                    using (var conn = new SqliteConnection(connectionString))
                    {
                        conn.Open();
                        string query = "INSERT INTO Costomers (Name, OrdersCompleted, Contact) VALUES (@Name, @OrdersCompleted, @Contact)";
                        using (var cmd = new SqliteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", Name);
                            cmd.Parameters.AddWithValue("@OrdersCompleted", OrdersCompleted);
                            cmd.Parameters.AddWithValue("@Contact", Contact);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

        public void Update()
        {
            try
            {
                using (var conn = new SqliteConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Costomers SET Name = @Name, OrdersCompleted = @OrdersCompleted, Contact = @Contact WHERE Id = @Id";
                    using (var cmd = new SqliteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", Id);
                        cmd.Parameters.AddWithValue("@Name", Name);
                        cmd.Parameters.AddWithValue("@OrdersCompleted", OrdersCompleted);
                        cmd.Parameters.AddWithValue("@Contact", Contact);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            Console.WriteLine("Update successful!");
                        else
                            Console.WriteLine("No rows updated. Check if the ID exists.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void Delete(int id)
            {
                try
                {
                    using (var conn = new SqliteConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM Costomers WHERE Id = @Id";
                        using (var cmd = new SqliteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
