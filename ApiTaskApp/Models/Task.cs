using ApiTaskApp.Enums;

namespace ApiTaskApp.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Priority Priority { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
    }
}
