using System.Collections.Generic;
using System.Data.SqlClient;

namespace BookRecommendations
{
    public class BookRepository
    {
        public List<Book> GetAll()
        {
            var result = new List<Book>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT book_id, title, author, genre, description, price FROM Books", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        result.Add(new Book
                        {
                            BookId = r.GetInt32(0),
                            Title = r.GetString(1),
                            Author = r.GetString(2),
                            Genre = r.IsDBNull(3) ? null : r.GetString(3),
                            Description = r.IsDBNull(4) ? null : r.GetString(4),
                            Price = r.GetDecimal(5)
                        });
                    }
                }
            }
            return result;
        }

        public List<Book> SearchByGenre(string genre)
        {
            var result = new List<Book>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT book_id, title, author, genre, description, price FROM Books WHERE genre = @g", conn);
                cmd.Parameters.AddWithValue("@g", genre);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        result.Add(new Book
                        {
                            BookId = r.GetInt32(0),
                            Title = r.GetString(1),
                            Author = r.GetString(2),
                            Genre = r.IsDBNull(3) ? null : r.GetString(3),
                            Description = r.IsDBNull(4) ? null : r.GetString(4),
                            Price = r.GetDecimal(5)
                        });
                    }
                }
            }
            return result;
        }
    }
}