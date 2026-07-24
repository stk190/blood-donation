using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Blood_Donation_Management.Data;
using Blood_Donation_Management.Models;

namespace Blood_Donation_Management.Controllers
{
    public class DonorController : Controller
    {
        private readonly BloodBankDBContext _context;

        public DonorController(BloodBankDBContext context)
        {
            _context = context;
        }


        // GET: Donor
        public IActionResult Index()
        {
            var donors = _context.Donors.ToList();

            return View(donors);
        }


        // GET: Donor/Details/5
        public IActionResult Details(int id)
        {
            var donor = _context.Donors
                .FirstOrDefault(d => d.DonorId == id);

            if (donor == null)
            {
                return NotFound();
            }

            return View(donor);
        }



        // GET: Donor/Create
        public IActionResult Create()
        {
            return View();
        }



        // POST: Donor/Create
        [HttpPost]
        public IActionResult Create(Donor donor)
        {

            // Server-side validation

            if (string.IsNullOrEmpty(donor.FullName))
            {
                ViewBag.Error = "Full Name is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.BloodGroup))
            {
                ViewBag.Error = "Blood Group is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.ContactNo))
            {
                ViewBag.Error = "Contact Number is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.City))
            {
                ViewBag.Error = "City is required";
                return View(donor);
            }



            _context.Donors.Add(donor);

            _context.SaveChanges();


            return RedirectToAction("Index");
        }




        // GET: Donor/Edit/5
        public IActionResult Edit(int id)
        {
            var donor = _context.Donors.Find(id);


            if (donor == null)
            {
                return NotFound();
            }


            return View(donor);
        }




        // POST: Donor/Edit
        [HttpPost]
        public IActionResult Edit(Donor donor)
        {

            if (string.IsNullOrEmpty(donor.FullName))
            {
                ViewBag.Error = "Full Name is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.BloodGroup))
            {
                ViewBag.Error = "Blood Group is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.ContactNo))
            {
                ViewBag.Error = "Contact Number is required";
                return View(donor);
            }


            if (string.IsNullOrEmpty(donor.City))
            {
                ViewBag.Error = "City is required";
                return View(donor);
            }



            _context.Donors.Update(donor);

            _context.SaveChanges();


            return RedirectToAction("Index");
        }





        // GET: Donor/Delete/5
        public IActionResult Delete(int id)
        {
            var donor = _context.Donors
                .FirstOrDefault(d => d.DonorId == id);


            if (donor == null)
            {
                return NotFound();
            }


            return View(donor);
        }





        // POST: Donor/Delete
        [HttpPost]
        public IActionResult DeleteConfirmed(int DonorId)
        {

            var donor = _context.Donors.Find(DonorId);


            if (donor != null)
            {
                _context.Donors.Remove(donor);

                _context.SaveChanges();
            }


            return RedirectToAction("Index");
        }



    }
}