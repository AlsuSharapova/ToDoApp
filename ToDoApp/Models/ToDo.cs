using System.ComponentModel.DataAnnotations;
using ToDoApp.Models.Enums;

namespace ToDoApp.Models {
    public class ToDo {

        public int Id { get; set; }


        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;


        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public ToDoStatus Status { get; set; } = ToDoStatus.Pending;

        public ToDoPriority Priority { get; set; } = ToDoPriority.Medium;
        public DateTime CreatedAt { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        public DateTime? Deadline { get; set; } 
    }
}
