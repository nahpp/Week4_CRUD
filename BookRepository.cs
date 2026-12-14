
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public class BookRepository
    {
        // CREATE - Add a book
        public bool Add(Book book)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"INSERT INTO dbo.Books
                            (Title, Author, Rating)
                            VALUES
                            (@Title, @Author, @Rating)";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100)
                .Value = book.Title;

            cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100)
                .Value = book.Author;

            cmd.Parameters.Add("@Rating", SqlDbType.Int)
                .Value = book.Rating;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // READ - Retrieve all books
        public List<Book> GetAll()
        {
            List<Book> books = new List<Book>();

            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"SELECT BookId, Title, Author, Rating
                            FROM dbo.Books
                            ORDER BY BookId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                books.Add(new Book
                {
                    BookId = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = reader.GetString(2),
                    Rating = reader.GetInt32(3)
                });
            }

            return books;
        }

        // UPDATE - Update a selected book
        public bool Update(Book book)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"UPDATE dbo.Books
                            SET Title = @Title,
                                Author = @Author,
                                Rating = @Rating
                            WHERE BookId = @BookId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100)
                .Value = book.Title;

            cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100)
                .Value = book.Author;

            cmd.Parameters.Add("@Rating", SqlDbType.Int)
                .Value = book.Rating;

            cmd.Parameters.Add("@BookId", SqlDbType.Int)
                .Value = book.BookId;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }

        // DELETE - Remove a selected book
        public bool Delete(int bookId)
        {
            using SqlConnection conn =
                DatabaseConnection.GetConnection();

            string query = @"DELETE FROM dbo.Books
                            WHERE BookId = @BookId";

            using SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@BookId", SqlDbType.Int)
                .Value = bookId;

            conn.Open();

            return cmd.ExecuteNonQuery() == 1;
        }
    }
}
