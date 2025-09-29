using System;
using Npgsql;

class Program
{
    static void Main()
    {
        // Connection string (update with your DB details)
        string connString = "Host=localhost;Port=5432;Username=postgres;Password=cp7kvt;Database=hostel_system";

        Console.WriteLine("=== Hostel Management System ===");

        // Enter student name
        Console.Write("Enter student name: ");
        string studentName = Console.ReadLine();

        // Choose hostel
        Console.WriteLine("Choose a hostel: 1. Chui  2. Simba  3. Ndovu");
        Console.Write("Enter choice (1-3): ");
        int choice = int.Parse(Console.ReadLine());

        string hostelName = choice switch
        {
            1 => "Chui",
            2 => "Simba",
            3 => "Ndovu",
            _ => "Unknown"
        };

        if (hostelName == "Unknown")
        {
            Console.WriteLine("Invalid choice. Exiting...");
            return;
        }

        // Insert into Postgres
        using (var conn = new NpgsqlConnection(connString))
        {
            conn.Open();
            string sql = "INSERT INTO hostel_allocations (student_name, hostel_name) VALUES (@name, @hostel)";

            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("name", studentName);
                cmd.Parameters.AddWithValue("hostel", hostelName);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine($"✅ Student '{studentName}' successfully allocated to hostel '{hostelName}'.");
                }
                else
                {
                    Console.WriteLine("❌ Failed to allocate hostel.");
                }
            }
        }
    }
}
