using Dapper;
using System.Data;
using Npgsql;

namespace ImageCompresserApi.Data
{
    public class ImageRepository
    {
        private readonly string _connectionString;

        public ImageRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AppConnection");
        }

        public async Task<int> SaveImageAsync(byte[] imageBytes)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                string query = "INSERT INTO images(data) VALUES (@data) RETURNING id;";
                var id = await db.ExecuteScalarAsync<int>(query, new { data = imageBytes });
                return id;
            }
        }

        public async Task<byte[]> GetImageByIdAsync(int id)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                string query = "SELECT data FROM images WHERE id = @id;";
                return await db.QueryFirstOrDefaultAsync<byte[]>(query, new { id });
            }
        }
    }
}
