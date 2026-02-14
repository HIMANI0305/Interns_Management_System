using K_assign.Models;
using Npgsql;

namespace K_assign.BAL
{
    public class InternHelper
    {
        private readonly string _connectionString;

        public InternHelper(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")!;
        }

        // ================= FETCH ALL =================
        public List<InternClass> FetchAllInterns()
        {
            List<InternClass> list = new();

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT i.*, t.""TopicName""
                             FROM t_internsdemo i
                             LEFT JOIN public.t_topic t
                             ON i.""TopicId"" = t.""TopicId""
                             ORDER BY i.""InternId"" ASC";

            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new InternClass
                {
                    InternId = Convert.ToInt32(reader["InternId"]),
                    InternName = reader["InternName"]?.ToString(),
                    Gender = reader["Gender"]?.ToString(),
                    TopicId = Convert.ToInt32(reader["TopicId"]),
                    DateOfPresentation =
                        ((DateOnly)reader["Date_Of_Presentation"])
                        .ToDateTime(TimeOnly.MinValue),
                    Status = Convert.ToBoolean(reader["Status"]),
                    TopicImage = reader["Topic_Image"]?.ToString(),

                    AssignedTopic = new TopicClass
                    {
                        TopicID = Convert.ToInt32(reader["TopicId"]),
                        TopicName = reader["TopicName"]?.ToString()
                    }
                });
            }

            return list;
        }

        // ================= FETCH BY ID =================
        public InternClass? FetchInternDetails(int id)
        {
            InternClass? intern = null;

            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string query = @"SELECT i.*, t.""TopicName""
                             FROM t_internsdemo i
                             LEFT JOIN public.t_topic t
                             ON i.""TopicId"" = t.""TopicId""
                             WHERE i.""InternId""=@id";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                intern = new InternClass
                {
                    InternId = Convert.ToInt32(reader["InternId"]),
                    InternName = reader["InternName"]?.ToString(),
                    Gender = reader["Gender"]?.ToString(),
                    TopicId = Convert.ToInt32(reader["TopicId"]),
                    DateOfPresentation =
                        ((DateOnly)reader["Date_Of_Presentation"])
                        .ToDateTime(TimeOnly.MinValue),
                    Status = Convert.ToBoolean(reader["Status"]),
                    TopicImage = reader["Topic_Image"]?.ToString(),

                    AssignedTopic = new TopicClass
                    {
                        TopicID = Convert.ToInt32(reader["TopicId"]),
                        TopicName = reader["TopicName"]?.ToString()
                    }
                };
            }

            return intern;
        }

        // ================= INSERT =================
        public void InsertIntern(InternClass intern)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string query = @"INSERT INTO public.t_internsdemo
                (""InternName"", ""Gender"", ""TopicId"",
                 ""Date_Of_Presentation"", ""Status"", ""Topic_Image"")
                 VALUES(@name,@gender,@topicId,@date,@status,@image)";

            using var cmd = new NpgsqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@name",
                intern.InternName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@gender",
                intern.Gender ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@topicId", intern.TopicId);
            cmd.Parameters.AddWithValue("@date", intern.DateOfPresentation);
            cmd.Parameters.AddWithValue("@status", intern.Status);
            cmd.Parameters.AddWithValue("@image",
                intern.TopicImage ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // ================= UPDATE =================
        public void UpdateExistingIntern(InternClass intern)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string query = @"UPDATE public.t_internsdemo SET
                            ""InternName""=@name,
                            ""Gender""=@gender,
                            ""TopicId""=@topicId,
                            ""Date_Of_Presentation""=@date,
                            ""Status""=@status,
                            ""Topic_Image""=@image
                            WHERE ""InternId""=@id";

            using var cmd = new NpgsqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", intern.InternId);
            cmd.Parameters.AddWithValue("@name",
                intern.InternName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@gender",
                intern.Gender ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@topicId", intern.TopicId);
            cmd.Parameters.AddWithValue("@date", intern.DateOfPresentation);
            cmd.Parameters.AddWithValue("@status", intern.Status);
            cmd.Parameters.AddWithValue("@image",
                intern.TopicImage ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // ================= DELETE =================
        public void DeleteExistingIntern(int id)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();

            string query = @"DELETE FROM t_internsdemo 
                             WHERE ""InternId""=@id";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
