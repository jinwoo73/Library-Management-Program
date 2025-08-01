using LibrarySQLite.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySQLite.Data
{
    public class RentalData
    {
        public bool BorrowBook(int userId, int bookId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        //1. Check whether the book is available first
                        string checkAvailabilityQuery = "SELECT IsAvailable FROM Books WHERE BookId = @bookId";
                        using (var checkCmd = new SQLiteCommand(checkAvailabilityQuery, connection, transaction))
                        {
                            checkCmd.Parameters.AddWithValue("@bookId", bookId);
                            var isAvailable = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (isAvailable == 0)
                            {
                                Console.WriteLine("Book is already borrowed.");
                                transaction.Rollback();
                                return false;
                            }
                        }

                        // 1. Add borrow record to BorrowRecords
                        string insertQuery = "INSERT INTO BorrowRecords (UserId, BookId, BorrowDate, ReturnDate) VALUES (@userId, @bookId, @borrowDate, @returnDate)";
                        using (var cmd = new SQLiteCommand(insertQuery, connection, transaction))
                        {

                            DateTime borrowDate = DateTime.Now;
                            DateTime returnDate = borrowDate.AddDays(14);

                            cmd.Parameters.AddWithValue("@userId", userId);
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.Parameters.AddWithValue("@borrowDate", borrowDate.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@returnDate", returnDate.ToString("yyyy-MM-dd"));
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Change IsAvailable status in Books table (0: borrowed)
                        string updateBookQuery = "UPDATE Books SET IsAvailable = 0 WHERE BookId = @bookId";
                        using (var cmd = new SQLiteCommand(updateBookQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error during borrowing: {ex.Message}"); 
                        return false;
                    }
                }
            }
        }


        public bool ReturnBook(int recordId, int bookId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Delete borrow record
                        string deleteRecordQuery = "DELETE FROM BorrowRecords WHERE RecordId = @recordId";
                        using (var cmd = new SQLiteCommand(deleteRecordQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@recordId", recordId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Update book availability
                        string updateBookQuery = "UPDATE Books SET IsAvailable = 1 WHERE BookId = @bookId";
                        using (var cmd = new SQLiteCommand(updateBookQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Error during returning: {ex.Message}");
                        return false;
                    }
                }
            }
        }


        public List<Rental> GetBorrowedBooksByUserId(int userId)
        {
            List<Rental> records = new List<Rental>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                // Retrieve borrow records by User ID (join with book title and username)
                string query = @"
                    SELECT
                        br.RecordId, br.UserId, br.BookId, br.BorrowDate, br.ReturnDate,
                        b.Title AS BookTitle,
                        u.Username AS Username
                    FROM BorrowRecords br
                    JOIN Books b ON br.BookId = b.BookId
                    JOIN Users u ON br.UserId = u.UserId
                    WHERE br.UserId = @userId AND b.isAvailable = 0
                    ORDER BY br.BorrowDate DESC"; 
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new Rental
                            {
                                RecordId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                BookId = reader.GetInt32(2),
                                BorrowDate = DateTime.Parse(reader.GetString(3)),
                                ReturnDate = DateTime.Parse(reader.GetString(4)),
                                BookTitle = reader.GetString(5),
                                Username = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            return records;
        }


        public List<Rental> GetBorrowedBooksByUserId2(int userId)
        {
            List<Rental> records = new List<Rental>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = @"
            SELECT
                br.RecordId, br.UserId, br.BookId, br.BorrowDate, br.ReturnDate,
                b.Title AS BookTitle, b.Author, b.Publisher, b.ISBN,
                u.Username AS Username
            FROM BorrowRecords br
            JOIN Books b ON br.BookId = b.BookId
            JOIN Users u ON br.UserId = u.UserId
            WHERE br.UserId = @userId AND b.IsAvailable = 0
            ORDER BY br.BorrowDate DESC";

                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new Rental
                            {
                                RecordId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                BookId = reader.GetInt32(2),
                                BorrowDate = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                                ReturnDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                                BookTitle = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Author = reader.IsDBNull(6) ? null : reader.GetString(6),
                                Publisher = reader.IsDBNull(7) ? null : reader.GetString(7),
                                ISBN = reader.IsDBNull(8) ? null : reader.GetString(8),
                                Username = reader.IsDBNull(9) ? null : reader.GetString(9)
                            });
                        }
                    }
                }
            }
            return records;
        }



        public List<Rental> GetAllBorrowedBooks()
        {
            List<Rental> records = new List<Rental>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                // Retrieve all borrow records (join with book title and username)
                string query = @"
                    SELECT
                        br.RecordId, br.UserId, br.BookId, br.BorrowDate, br.ReturnDate,
                        b.Title AS BookTitle,
                        u.Username AS Username
                    FROM BorrowRecords br
                    JOIN Books b ON br.BookId = b.BookId
                    JOIN Users u ON br.UserId = u.UserId
                    ORDER BY br.BorrowDate DESC";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new Rental
                            {
                                RecordId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                BookId = reader.GetInt32(2),
                                BorrowDate = DateTime.Parse(reader.GetString(3)),
                                ReturnDate = DateTime.Parse(reader.GetString(4)),
                                BookTitle = reader.GetString(5),
                                Username = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            return records;
        }
    }
}
