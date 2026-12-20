using System.Collections.Generic;
using System.Data.SqlClient;

namespace BookRecommendations
{
    public class EventRepository
    {
        public void AddEvent(int userId, int bookId, string type)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Events(user_id, book_id, event_type) VALUES(@u, @b, @t)", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@b", bookId);
                cmd.Parameters.AddWithValue("@t", type);
                cmd.ExecuteNonQuery();
            }
        }

        public List<int> GetBookIdsByUser(int userId)
        {
            var ids = new List<int>();
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT DISTINCT book_id FROM Events WHERE user_id = @u", conn);
                cmd.Parameters.AddWithValue("@u", userId);
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) ids.Add(r.GetInt32(0));
            }
            return ids;
        }
    }
}