using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Data;
using ToDoApp.Models;
using ToDoApp.ViewModels;

namespace ToDoApp.Controllers {
    public class ToDoController : Controller {

        private readonly ApplicationDbContext _context;

        public ToDoController(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<IActionResult> Index(ToDoStatus? status) {

            var todos = await _context.ToDos.ToListAsync();

            ToDoIndexViewModel viewModel = new ToDoIndexViewModel() {
                ToDos = status.HasValue
                ? todos.Where(x => x.Status == status.Value).ToList()
                : todos,
                TotalCount = todos.Count,
                PendingCount = todos.Count(x => x.Status == ToDoStatus.Pending),
                InProgressCount = todos.Count(x => x.Status == ToDoStatus.InProgress),
                CompletedCount = todos.Count(x => x.Status == ToDoStatus.Completed)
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
            if (!ModelState.IsValid) {
                return View(todo);
            }

            if (todo.Id == 0) {
                _context.ToDos.Add(todo);
            }
            else {
                _context.ToDos.Update(todo);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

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
