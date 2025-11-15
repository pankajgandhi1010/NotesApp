using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notes.Data;
using Notes.Models;

namespace Notes.Controllers
{
    public class NotesController : Controller
    {
        private readonly AppDbContext _context;

        public NotesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // notes in reverse chronological order
            var notes = await _context.Notes
                .OrderByDescending(n => n.CreatedOn)
                .ToListAsync();
            return View(notes);
        }

        /// <summary>
        ///  Create Note View
        /// </summary>
        /// <returns>View</returns>
        public IActionResult Create()
        {
            var note = new Note
            {
                CreatedOn = DateTime.Now,
                Priority = 1
            };
            return View(note);
        }

        /// <summary>
        /// Create Notes
        /// </summary>
        /// <param name="note">Notes Model</param>
        /// <returns>View</returns>
        [HttpPost]
        public async Task<IActionResult> Create(Note note)
        {
            // check the validity of the model and save the changes
            if (ModelState.IsValid)
            {
                _context.Notes.Add(note);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        /// <summary>
        /// Get Notes By ID
        /// </summary>
        /// <param name="id">Notes ID</param>
        /// <returns>View</returns>
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            return View(note);
        }

        /// <summary>
        /// Edit Notes
        /// </summary>
        /// <param name="note">Note Model</param>
        /// <returnsView></returns>
        [HttpPost]
        public async Task<IActionResult> Edit(Note note)
        {
            if (ModelState.IsValid)
            {
                _context.Update(note);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(note);
        }

        /// <summary>
        /// find Note  by ID for Delete
        /// </summary>
        /// <param name="id">Note ID</param>
        /// <returns>View</returns>
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            return View(note);
        }

        /// <summary>
        /// Delete Confirm View
        /// </summary>
        /// <param name="id">Note ID</param>
        /// <returns>View</returns>
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var note = await _context.Notes.FindAsync(id);

            if (note == null)
            {
                return NotFound();
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Note Details View
        /// </summary>
        /// <param name="id">Note ID</param>
        /// <returns>View</returns>
        public async Task<IActionResult> Details(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            return View(note);
        }
    }
}
