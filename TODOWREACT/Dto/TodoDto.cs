namespace TODOWREACT.Dto
{
    public record TodoDto
    {
        public int Id { get; set; }
        public string? title { get; set; }
        public bool isCompleted { get; set; }
    }
}
