using Microsoft.Data.SqlClient;
using WebScrapingPractic.Models;

namespace WebScrapingPractic.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly string _connectionString;
        public NewsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("default")!;
        }

        public async Task<ICollection<News>> GetAllNews()
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Title, Date, Image, Link, CreatedAt FROM News";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        var newsList = new List<News>();
                        while (await reader.ReadAsync())
                        {
                            newsList.Add(new News
                            {
                                Title = reader.GetString(0),
                                Date = reader.GetDateTime(1),
                                ImageUrl = reader.GetString(2),
                                Link = reader.GetString(3),
                                CreatedAt = reader.GetDateTime(4)
                            });
                        }
                        return newsList;
                    }
                }
            }
        }

        public async Task InsertNews(IEnumerable<News> news)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                foreach (var item in news)
                {
                    string query= @"IF NOT EXISTS (SELECT 1 FROM News WHERE Title = @Title AND Date = @Date)
                                   BEGIN
                                       INSERT INTO News (Title, Date, Image, Link, CreatedAt)
                                       VALUES (@Title, @Date, @Image, @Link, @CreatedAt)
                                   END";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Title", item.Title);
                        command.Parameters.AddWithValue("@Date", item.Date);
                        command.Parameters.AddWithValue("@Image", item.ImageUrl);
                        command.Parameters.AddWithValue("@Link", item.Link);
                        command.Parameters.AddWithValue("@CreatedAt", item.CreatedAt);
                        await command.ExecuteNonQueryAsync();
                    }
                }

            }        

        }

    }
}
