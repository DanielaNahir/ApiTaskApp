namespace ApiTaskApp.DTOs.Task
{
    public class ResponseTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
    }
}
