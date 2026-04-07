using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.Models;

namespace ToDoList.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ExamController : Controller
    {
         ApplicationDbContext _context=new ApplicationDbContext();

        

       
        public IActionResult Index(DateTime? searchDate, int page = 1)
        {
            int pageSize = 5;
            var query = _context.Exams.AsQueryable();

            if (searchDate.HasValue)
            {
                query = query.Where(t => t.DeadLine.Date == searchDate.Value.Date);
            }

            int totalItems = query.Count();

            var data = query
                .OrderByDescending(t => t.DeadLine)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            ViewBag.SearchDate = searchDate?.ToString("yyyy-MM-dd");

            return View(data);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        
        public IActionResult Create(Exam exam)
        {
            if (ModelState.IsValid)
            {
                _context.Exams.Add(exam);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(exam);
        }

        
        public IActionResult Edit(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam == null) return NotFound();

            return View(exam);
        }

        [HttpPost]
        
        public IActionResult Edit(Exam exam)
        {
            if (ModelState.IsValid)
            {
                _context.Exams.Update(exam);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(exam);
        }

        // ================== DELETE ==================
        public IActionResult Delete(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam == null) return NotFound();

            return View(exam);
        }

        [HttpPost, ActionName("Delete")]
        
        public IActionResult DeleteConfirmed(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}