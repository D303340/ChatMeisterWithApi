using System.Text.Json.Serialization;

namespace ChatSharedData
{
    public class Message
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public string Author { get; set; }
        public string Text { get; set; }

        [JsonIgnore]
        public Chat Chat { get; set; }
    }
}
