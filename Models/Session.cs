namespace asp_net_api.Models
{
    public class Session
    {
        public int Id { get; set; }
        public string token { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime expiresAt { get; set; }
        public int userId { get; set; }
    }
}
