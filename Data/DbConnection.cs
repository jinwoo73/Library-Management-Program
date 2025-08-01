using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibrarySQLite.Data
{
    public static class DbConnection
    {
        private static string dbFileName = "LibraryDB.db";
        private static string dbFilePath = Path.Combine(Application.StartupPath, dbFileName); 
        private static string connectionString = $"Data Source={dbFilePath};Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFilePath))
            {
                SQLiteConnection.CreateFile(dbFilePath);
                using (var connection = GetConnection())
                {
                    connection.Open();
                    string createUsersTable = @"
                    CREATE TABLE Users (
                        UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        isAdmin INTEGER NOT NULL
                    );";
                    string createBooksTable = @"
                    CREATE TABLE Books (
                        BookId INTEGER PRIMARY KEY AUTOINCREMENT,
                        Title TEXT NOT NULL,
                        Author TEXT NOT NULL,
                        Publisher TEXT,
                        ISBN TEXT UNIQUE,
                        IsAvailable INTEGER NOT NULL
                    );";
                    string createBorrowRecordsTable = @"
                    CREATE TABLE BorrowRecords (
                        RecordId INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        BookId INTEGER NOT NULL,
                        BorrowDate TEXT,
                        ReturnDate TEXT,
                        FOREIGN KEY (UserId) REFERENCES Users(UserId),
                        FOREIGN KEY (BookId) REFERENCES Books(BookId)
                    );";

                    using (var cmd = new SQLiteCommand(connection))
                    {
                        cmd.CommandText = createUsersTable;
                        cmd.ExecuteNonQuery();
                        cmd.CommandText = createBooksTable;
                        cmd.ExecuteNonQuery();
                        cmd.CommandText = createBorrowRecordsTable;
                        cmd.ExecuteNonQuery();

                        // Add default admin user (IsAdmin = 1)
                        string addAdmin = "INSERT INTO Users (Username, Password, IsAdmin) VALUES (@username, @password, @isAdmin)";
                        cmd.CommandText = addAdmin;
                        cmd.Parameters.AddWithValue("@username", "admin");
                        cmd.Parameters.AddWithValue("@password", "admin123"); 
                        cmd.Parameters.AddWithValue("@isAdmin", 1); // 1 for Admin
                        cmd.ExecuteNonQuery();
                    }
                    connection.Close();
                }
                MessageBox.Show("Database has been successfully created. Basic admin account (admin/admin123) has been added.", "Database initialization", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
