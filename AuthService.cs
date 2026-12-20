using System.Data.SqlClient;

namespace BookRecommendations
{
    public class AuthService
    {
        public User Login(string email)
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT user_id, name, email, role FROM Users WHERE email = @e", conn);
                cmd.Parameters.AddWithValue("@e", email);

                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        return new User
                        {
                            UserId = r.GetInt32(0),
                            Name = r.GetString(1),
                            Email = r.GetString(2),
                            Role = r.GetString(3)
                        };
                    }
                }
            }
            return null;
        }

        public void Register(string name, string email, string role = "buyer")
        {
            using (var conn = Db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Users(name, email, role) VALUES(@n, @e, @r)", conn);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@r", role);
                cmd.ExecuteNonQuery();
            }
        }
    }
}