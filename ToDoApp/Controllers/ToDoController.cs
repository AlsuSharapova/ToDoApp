using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoApp.Data;
using ToDoApp.Models;

namespace ToDoApp.Controllers {
    public class ToDoController : Controller {

        private readonly ApplicationDbContext _context;

        public ToDoController(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<IActionResult> Index() {

            var todos = await _context.ToDos.ToListAsync();

            return View(todos);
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
    }
}
