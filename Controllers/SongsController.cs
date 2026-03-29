using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using DoAn_AmNhac.Models;

namespace DoAn_AmNhac.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SongsController : ControllerBase
    {
        private readonly string _connectionString = "Server=LAPTOP-T4OMK4P6;Database=DoAn_nhom12;Integrated Security=True;TrustServerCertificate=True;";


        [HttpGet]
        public IActionResult GetAllSongs()
        {
            List<Song> songList = new List<Song>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Songs", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            songList.Add(new Song
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Title = reader["title"].ToString(),
                                Artist = reader["artist"].ToString(),
                                FilePath = reader["file_path"].ToString(),
                                Duration = Convert.ToInt64(reader["duration"]),
                                IsFavorite = Convert.ToInt32(reader["is_favorite"])
                            });
                        }
                    }
                }
            }
            return Ok(songList);
        }

        
        [HttpPost]
        public IActionResult AddSong([FromBody] Song newSong)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Songs (title, artist, file_path, duration, is_favorite) VALUES (@title, @artist, @filePath, @duration, @isFavorite)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", newSong.Title);
                    cmd.Parameters.AddWithValue("@artist", newSong.Artist);
                    cmd.Parameters.AddWithValue("@filePath", newSong.FilePath);
                    cmd.Parameters.AddWithValue("@duration", newSong.Duration);
                    cmd.Parameters.AddWithValue("@isFavorite", newSong.IsFavorite);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Thêm bài hát thành công!" });
        }

     
        [HttpDelete("{id}")]
        public IActionResult DeleteSong(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Songs WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Xóa bài hát thành công!" });
        }

        
        [HttpPut("favorite/{id}")]
        public IActionResult UpdateFavorite(int id, [FromBody] int isFavorite)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Songs SET is_favorite = @isFav WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@isFav", isFavorite);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Ok(new { message = "Cập nhật yêu thích thành công!" });
        }
    }
}