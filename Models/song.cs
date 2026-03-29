namespace DoAn_AmNhac.Models
{
    public class Song
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string FilePath { get; set; }
        public long Duration { get; set; }
        public int IsFavorite { get; set; }
    }
}