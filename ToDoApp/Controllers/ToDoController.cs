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
        public async Task<IActionResult> Index(ToDoStatus? status, string? search,
            string? sortBy, bool ascending = true, int page = 1) {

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

            switch (sortBy) {
                case nameof(ToDo.Title):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.Title).ToList()
                        : filteredTodos.OrderByDescending(x => x.Title).ToList();
                    break;
                case nameof(ToDo.Description):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.Description).ToList()
                        : filteredTodos.OrderByDescending(x => x.Description).ToList();
                    break;
                case nameof(ToDo.Status):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.Status).ToList()
                        : filteredTodos.OrderByDescending(x => x.Status).ToList();
                    break;
                case nameof(ToDo.Priority):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.Priority).ToList()
                        : filteredTodos.OrderByDescending(x => x.Priority).ToList();
                    break;
                case nameof(ToDo.Deadline):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.Deadline).ToList()
                        : filteredTodos.OrderByDescending(x => x.Deadline).ToList();
                    break;
                case nameof(ToDo.CreatedAt):
                    filteredTodos = ascending
                        ? filteredTodos.OrderBy(x => x.CreatedAt).ToList()
                        : filteredTodos.OrderByDescending(x => x.CreatedAt).ToList();
                    break;
                default:
                    break;
            }

            const int pageSize = 5;

            int totalPages = (int)Math.Ceiling((double)filteredTodos.Count / pageSize);

            if (totalPages == 0) {
                page = 1;
            }
            else if (page < 1) {
                page = 1;
            }
            else if (page > totalPages) {
                page = totalPages;
            }

            ToDoIndexViewModel viewModel = new ToDoIndexViewModel() {
                ToDos = filteredTodos.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                TotalCount = todos.Count,
                PendingCount = todos.Count(x => x.Status == ToDoStatus.Pending),
                InProgressCount = todos.Count(x => x.Status == ToDoStatus.InProgress),
                CompletedCount = todos.Count(x => x.Status == ToDoStatus.Completed),
                Search = search,
                SelectedStatus = status,
                SortBy = sortBy,
                Ascending = ascending,
                CurrentPage = page,
                TotalPages = totalPages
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
        public async Task<IActionResult> Delete(
    int id,
    ToDoStatus? status,
    string? search,
    string? sortBy,
    bool ascending = true,
    int page = 1) {
            var todo = await _context.ToDos.FirstOrDefaultAsync(x => x.Id == id);

            if (todo == null) {
                return NotFound();
            }

            _context.ToDos.Remove(todo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new {
                status,
                search,
                sortBy,
                ascending,
                page
            });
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
