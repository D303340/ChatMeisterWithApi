namespace ChatSharedData
{
    public class Chat
    {
        public int Id { get; set; }
        public List<Message> Messages { get; set; } = new List<Message>();
    }
}
