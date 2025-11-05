using System.ComponentModel.DataAnnotations;

namespace Presniakova.Models
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int UserId { get; set; }
        public bool IsCompleted { get; set; }
    }
}

