using LibrarySQLite.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySQLite.Data
{
    public class UserData
    {
        public User GetUserByUsername(string username)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT UserId, Username, Password, IsAdmin FROM Users WHERE Username = @username";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                IsAdmin = reader.GetInt32(3) == 1 
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool AddUser(User user)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Users (Username, Password, IsAdmin) VALUES (@username, @password, @isAdmin)";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password); 
                        cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin ? 1 : 0); 
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint) // UNIQUE constraint violation (duplicate username)
                {
                    throw new Exception("Username already exists.", ex);
                }
                throw new Exception($"Database error during user addition: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during user addition: {ex.Message}", ex);
            }
        }

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT UserId, Username, Password, IsAdmin FROM Users"; 
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new User
                            {
                                UserId = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                IsAdmin = reader.GetInt32(3) == 1 
                            });
                        }
                    }
                }
            }
            return users;
        }

        public bool UpdateUser(User user)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Users SET Username = @username, Password = @password, IsAdmin = @isAdmin WHERE UserId = @userId";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin ? 1 : 0); 
                        cmd.Parameters.AddWithValue("@userId", user.UserId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint) // UNIQUE constraint violation (duplicate username)
                {
                    throw new Exception("Username already exists.", ex);
                }
                throw new Exception($"Database error during user update: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during user update: {ex.Message}", ex);
            }
        }

        public bool DeleteUser(int userId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                // Borrow records for the user will also be deleted due to FOREIGN KEY ON DELETE CASCADE
                string query = "DELETE FROM Users WHERE UserId = @userId";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
