using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Blood_Donation_Management.Data;
using Blood_Donation_Management.Models;

namespace Blood_Donation_Management.Controllers
{
    public class DonationController : Controller
    {
        private readonly BloodBankDBContext _context;

        public DonationController(BloodBankDBContext context)
        {
            _context = context;
        }



        public async Task<IActionResult> Index()
        {
            var donations = await _context.Donations
                .Include(d => d.Donor)
                .ToListAsync();

            return View(donations);
        }



        public IActionResult Create()
        {
            ViewBag.Donors = _context.Donors.ToList();
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(Donation donation)
        {
            ModelState.Remove("Donor");

            if(ModelState.IsValid)
            {
                _context.Donations.Add(donation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }


            foreach(var error in ModelState.Values)
            {
                foreach(var e in error.Errors)
                {
                    Console.WriteLine(e.ErrorMessage);
                }
            }


            ViewBag.Donors = _context.Donors.ToList();

            return View(donation);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var donation = await _context.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if(donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        //edit
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var donation = await _context.Donations.FindAsync(id);

            if(donation == null)
            {
                return NotFound();
            }

            ViewBag.Donors = _context.Donors.ToList();

            return View(donation);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Donation donation)
        {
            ModelState.Remove("Donor");

            if(id != donation.DonationId)
            {
                return NotFound();
            }


            if(ModelState.IsValid)
            {
                _context.Update(donation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }


            ViewBag.Donors = _context.Donors.ToList();

            return View(donation);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var donation = await _context.Donations
                .Include(d => d.Donor)
                .FirstOrDefaultAsync(d => d.DonationId == id);

            if(donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var donation = await _context.Donations.FindAsync(id);

            if(donation != null)
            {
                _context.Donations.Remove(donation);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}