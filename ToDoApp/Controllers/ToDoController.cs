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

            IQueryable<ToDo> query = _context.ToDos;

            if (status.HasValue) {
                query = query.Where(x => x.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search)) {
                query = query.Where(x => x.Title.Contains(search)
                                      || x.Description.Contains(search));
            }

            switch (sortBy) {
                case nameof(ToDo.Title):
                    query = ascending ? query.OrderBy(x => x.Title) : query.OrderByDescending(x => x.Title);
                    break;
                case nameof(ToDo.Description):
                    query = ascending ? query.OrderBy(x => x.Description) : query.OrderByDescending(x => x.Description);
                    break;
                case nameof(ToDo.Status):
                    query = ascending ? query.OrderBy(x => x.Status) : query.OrderByDescending(x => x.Status);
                    break;
                case nameof(ToDo.Priority):
                    query = ascending ? query.OrderBy(x => x.Priority) : query.OrderByDescending(x => x.Priority);
                    break;
                case nameof(ToDo.Deadline):
                    query = ascending ? query.OrderBy(x => x.Deadline) : query.OrderByDescending(x => x.Deadline);
                    break;
                case nameof(ToDo.CreatedAt):
                    query = ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt);
                    break;
                default:
                    query = query.OrderBy(x => x.Id); // чтобы порядок на страницах был стабильным
                    break;
            }

            const int pageSize = 10;

            int filteredCount = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)filteredCount / pageSize);

            if (totalPages == 0) {
                page = 1;
            }
            else if (page < 1) {
                page = 1;
            }
            else if (page > totalPages) {
                page = totalPages;
            }

            var pageTodos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ToDoIndexViewModel viewModel = new ToDoIndexViewModel() {
                ToDos = pageTodos,
                TotalCount = await _context.ToDos.CountAsync(),
                PendingCount = await _context.ToDos.CountAsync(x => x.Status == ToDoStatus.Pending),
                InProgressCount = await _context.ToDos.CountAsync(x => x.Status == ToDoStatus.InProgress),
                CompletedCount = await _context.ToDos.CountAsync(x => x.Status == ToDoStatus.Completed),
                Search = search,
                SelectedStatus = status,
                SortBy = sortBy,
                Ascending = ascending,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            if (id == 0) {
                return View(new ToDo { Deadline = DateTime.Now.AddDays(1) });
            }

            var todo = await _context.ToDos.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            return todo == null ? NotFound() : View(todo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ToDo model) {

            ToDo? entity = null;

            if (model.Id != 0) {
                entity = await _context.ToDos.FirstOrDefaultAsync(x => x.Id == model.Id);
                if (entity == null) {
                    return NotFound();
                }
            }

            bool deadlineChanged = entity == null || entity.Deadline != model.Deadline;
            if (deadlineChanged && model.Deadline <= DateTime.Now) {
                ModelState.AddModelError(nameof(model.Deadline),
                    "Deadline must be later than the current date and time.");
            }

            if (!ModelState.IsValid) {
                return View(model);
            }

            if (entity == null) {
                entity = new ToDo { CreatedAt = DateTime.Now };
                _context.ToDos.Add(entity);
            }

            entity.Title = model.Title;
            entity.Description = model.Description;
            entity.Status = model.Status;
            entity.Priority = model.Priority;
            entity.Deadline = model.Deadline;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, ToDoStatus? status, string? search,
            string? sortBy, bool ascending = true, int page = 1) {

            int deleted = await _context.ToDos
                .Where(x => x.Id == id)
                .ExecuteDeleteAsync();

            if (deleted == 0) {
                return NotFound();
            }

            return RedirectToAction(nameof(Index), new {
                status,
                search,
                sortBy,
                ascending,
                page
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCompleted(ToDoStatus? status, string? search,
        string? sortBy, bool ascending = true, int page = 1) {

            await _context.ToDos
                .Where(x => x.Status == ToDoStatus.Completed)
                .ExecuteDeleteAsync();

            return RedirectToAction(nameof(Index), new {
                status,
                search,
                sortBy,
                ascending,
                page
            });
        }
    }
}
