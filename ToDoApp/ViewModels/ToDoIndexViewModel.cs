using ToDoApp.Models;
using ToDoApp.Models.Enums;

namespace ToDoApp.ViewModels {
    public class ToDoIndexViewModel {
        public List<ToDo> ToDos { get; set; } = new();

        public int TotalCount { get; set; }

        public int PendingCount { get; set; }

        public int InProgressCount { get; set; }

        public int CompletedCount { get; set; }

        public string? Search { get; set; }

        public ToDoStatus? SelectedStatus { get; set; }
        public string? SortBy { get; set; }

        public bool Ascending { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public int PageSize { get; set; }

    }
}
