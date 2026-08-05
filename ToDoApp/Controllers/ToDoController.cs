using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Data;
using ToDoApp.Models;
using ToDoApp.Models.Enums;
using ToDoApp.ViewModels;

namespace ToDoApp.Controllers {
    public class ToDoController : Controller {

        private readonly ApplicationDbContext _context;

        public ToDoController(ApplicationDbContext context) {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ToDoStatus? status, string? search) {

            var todos = await _context.ToDos.ToListAsync();

            var filteredTodos = todos;

            if (status.HasValue) {
                filteredTodos = filteredTodos
                    .Where(x => x.Status == status.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search)) {
                filteredTodos = filteredTodos
                    .Where(x => x.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || x.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ToDoIndexViewModel viewModel = new ToDoIndexViewModel() {
                ToDos = filteredTodos,
                TotalCount = todos.Count,
                PendingCount = todos.Count(x => x.Status == ToDoStatus.Pending),
                InProgressCount = todos.Count(x => x.Status == ToDoStatus.InProgress),
                CompletedCount = todos.Count(x => x.Status == ToDoStatus.Completed),
                Search = search,
                SelectedStatus = status,
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            ToDo? todo = id == default
                ? new ToDo()
                : await _context.ToDos.FirstOrDefaultAsync(x => x.Id == id);

            if (todo == null) {
                return NotFound();
            }

            return View(todo);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ToDo todo) {

            if (todo.Deadline <= DateTime.Now) {
                ModelState.AddModelError(nameof(todo.Deadline),
                    "Deadline must be later than the current date and time.");
            }

            if (!ModelState.IsValid) {
                return View(todo);
            }

            if (todo.Id == 0) {
                todo.CreatedAt = DateTime.Now;
                _context.ToDos.Add(todo);
            }
            else {
                _context.ToDos.Update(todo);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id) {
            var todo = await _context.ToDos.FirstOrDefaultAsync(x => x.Id == id);
            if (todo == null) {
                return NotFound();
            }
            _context.ToDos.Remove(todo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCompleted() {

            var completedTasks = await _context.ToDos
                .Where(x => x.Status == ToDoStatus.Completed)
                .ToListAsync();

            _context.ToDos.RemoveRange(completedTasks);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));

        }
    }
}
