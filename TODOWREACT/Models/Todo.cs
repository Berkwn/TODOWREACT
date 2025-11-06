namespace TODOWREACT.Models
{
    public class Todo
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool isCompleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int UserId { get; set; }  // 🔸 Kullanıcıya ait ID
        public User? User { get; set; }
    }
}
