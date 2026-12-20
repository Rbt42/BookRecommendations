using System.Data.SqlClient;

namespace BookRecommendations
{
    public class RatingRepository
    {
        public void AddRating(int userId, int bookId, int value)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Ratings(user_id, book_id, rating_value) VALUES(@u, @b, @v)", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.Parameters.AddWithValue("@v", value);
                cmd.ExecuteNonQuery();
            }
        }
    }
}