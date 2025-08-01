using LibrarySQLite.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySQLite.Data
{
    public class BookData
    {
        public bool AddBook(Book book)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Books (Title, Author, Publisher, ISBN, IsAvailable) VALUES (@title, @author, @publisher, @isbn, @isAvailable)";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@title", book.Title);
                        cmd.Parameters.AddWithValue("@author", book.Author);
                        cmd.Parameters.AddWithValue("@publisher", book.Publisher);
                        cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                        cmd.Parameters.AddWithValue("@isAvailable", book.IsAvailable ? 1 : 0);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint) // UNIQUE constraint violation (duplicate ISBN)
                {
                    throw new Exception("ISBN already exists.", ex);
                }
                throw new Exception($"Database error during book addition: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during book addition: {ex.Message}", ex);
            }
        }

        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT BookId, Title, Author, Publisher, ISBN, IsAvailable FROM Books";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            books.Add(new Book
                            {
                                BookId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Author = reader.GetString(2),
                                Publisher = reader.IsDBNull(3) ? null : reader.GetString(3),
                                ISBN = reader.IsDBNull(4) ? null : reader.GetString(4),
                                IsAvailable = reader.GetInt32(5) == 1
                            });
                        }
                    }
                }
            }
            return books;
        }

        public List<Rental> GetAllBooksForAdmin()
        {
            List<Rental> rentals = new List<Rental>();
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = @"
        SELECT b.BookId, b.Title, b.Author, b.Publisher, b.ISBN, b.IsAvailable, 
               br.BorrowDate, br.ReturnDate, u.Username, br.RecordId, br.UserId
        FROM Books b
        LEFT JOIN BorrowRecords br ON b.BookId = br.BookId
        LEFT JOIN Users u ON br.UserId = u.UserId
        ORDER BY b.BookId ASC
        ";

                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rentals.Add(new Rental
                            {
                                BookId = reader.GetInt32(0),
                                BookTitle = reader.IsDBNull(1) ? null : reader.GetString(1),
                                Author = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Publisher = reader.IsDBNull(3) ? null : reader.GetString(3),
                                ISBN = reader.IsDBNull(4) ? null : reader.GetString(4),
                                IsAvailable = reader.GetInt32(5) == 1,
                                BorrowDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                                ReturnDate = reader.IsDBNull(7) ? (DateTime?)null : reader.GetDateTime(7),
                                Username = reader.IsDBNull(8) ? null : reader.GetString(8),
                                RecordId = reader.IsDBNull(9) ? 0 : reader.GetInt32(9),
                                UserId = reader.IsDBNull(10) ? 0 : reader.GetInt32(10)
                            });
                        }
                    }
                }
            }
            return rentals;
        }
        public Book GetBookById(int bookId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                string query = "SELECT BookId, Title, Author, Publisher, ISBN, IsAvailable FROM Books WHERE BookId = @bookId";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@bookId", bookId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Book
                            {
                                BookId = reader.GetInt32(0),
                                Title = reader.GetString(1),
                                Author = reader.GetString(2),
                                Publisher = reader.IsDBNull(3) ? null : reader.GetString(3),
                                ISBN = reader.IsDBNull(4) ? null : reader.GetString(4),
                                IsAvailable = reader.GetInt32(5) == 1
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool UpdateBook(Book book)
        {
            try
            {
                using (var connection = DbConnection.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE Books SET Title = @title, Author = @author, Publisher = @publisher, ISBN = @isbn, IsAvailable = @isAvailable WHERE BookId = @bookId";
                    using (var cmd = new SQLiteCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@title", book.Title);
                        cmd.Parameters.AddWithValue("@author", book.Author);
                        cmd.Parameters.AddWithValue("@publisher", book.Publisher);
                        cmd.Parameters.AddWithValue("@isbn", book.ISBN);
                        cmd.Parameters.AddWithValue("@isAvailable", book.IsAvailable ? 1 : 0);
                        cmd.Parameters.AddWithValue("@bookId", book.BookId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint) // UNIQUE constraint violation (duplicate ISBN)
                {
                    throw new Exception("ISBN already exists.", ex);
                }
                throw new Exception($"Database error during book update: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during book update: {ex.Message}", ex);
            }
        }

        public bool DeleteBook(int bookId)
        {
            using (var connection = DbConnection.GetConnection())
            {
                connection.Open();
                // If there are borrow records for this book, they will be deleted due to FOREIGN KEY ON DELETE CASCADE
                string query = "DELETE FROM Books WHERE BookId = @bookId";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@bookId", bookId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
