using ApiTaskApp.Enums;
using System.ComponentModel.DataAnnotations;

namespace ApiTaskApp.DTOs.Task
{
    public class UpdateTaskDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [EnumDataType(typeof(Priority))]
        public Priority Priority { get; set; }
    }
}
