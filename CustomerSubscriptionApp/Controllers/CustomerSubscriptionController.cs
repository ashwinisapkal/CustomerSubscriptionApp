using CustomerSubscriptionApp.Data;
using CustomerSubscriptionApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomerSubscriptionApp.Controllers
{

    [Authorize]
    public class CustomerSubscriptionController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CustomerSubscriptionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.CustomerSubscriptions.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerSubscription model)
        {
            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.CustomerSubscriptions.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerSubscription model)
        {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.CustomerSubscriptions.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.CustomerSubscriptions.FindAsync(id);
            _context.CustomerSubscriptions.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Route("api/subscription/updatecount")]
        public async Task<IActionResult> UpdateCount([FromBody] UpdateCountDto dto)
        {
            var sub = await _context.CustomerSubscriptions
                .FirstOrDefaultAsync(s => s.CustomerId == dto.CustomerId && s.SubscriptionName == dto.SubscriptionName);

            if (sub == null) return NotFound();

            if (dto.Operation == "inc") sub.SubscriptionCount += dto.Amount;
            else if (dto.Operation == "dec") sub.SubscriptionCount = Math.Max(0, sub.SubscriptionCount - dto.Amount);

            await _context.SaveChangesAsync();
            return Ok(sub);
        }
    }
}