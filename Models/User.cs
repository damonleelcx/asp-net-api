namespace asp_net_api.Models
{
    public class User
    {
        public int Id { get; set; }

        public string email { get; set; }

        public string password { get; set; }

        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }

    }
}
