using System.ComponentModel.DataAnnotations;

namespace ToDoApp.Models {
    public class ToDo {

        public int Id { get; set; }


        [Required(ErrorMessage = "Title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;


        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public ToDoStatus Status { get; set; } = ToDoStatus.Pending;
    }
}
