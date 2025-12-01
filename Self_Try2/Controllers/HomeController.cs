using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Self_Try2.Models;

namespace Self_Try2.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmployeeDBContex context;

        public HomeController(EmployeeDBContex context)
        {
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            var data = await context.Employees.ToListAsync();
            return View(data);
        }

        //public async Task<IActionResult> Index()
        //{
        //    return View();
        //}
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost, ActionName("Create")]

        public async Task<IActionResult> Createmod(Employee id)

        {
          
            if (ModelState.IsValid)
            {
                 await context.Employees.AddAsync(id);
                 await context.SaveChangesAsync();
                 return RedirectToAction("Index");



                

            }
            return View(id);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if(id==null|| context.Employees == null)
            {

                return NotFound();


            }
            var emp= await context.Employees.FindAsync(id);
            return View(emp);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int? id ,Employee emp)
        {  if (id==null||id!=emp.EmployeeID)
                {
                return NotFound();
            }

        if(ModelState.IsValid)
            {

                context.Employees.Update(emp);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");


            }

            return View(emp);
        }



        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || context.Employees == null)
            {
                return NotFound();
            }
            var data = await context.Employees.FirstOrDefaultAsync(m => m.EmployeeID == id);

            if (data == null)
                {
                return NotFound();
            }

            return View(data);
        }




        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || context.Employees == null)
            {
                return NotFound();
            }
            var data = await context.Employees.FirstOrDefaultAsync(m => m.EmployeeID == id);
            if (data == null)
            {
                return NotFound();
            }
            return View(data);
            }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> Deletemod(int? id)

        {
           var data= await context.Employees.FindAsync(id);
            if (data != null)
            {
                context.Employees.Remove(data);
                await context.SaveChangesAsync();
            }
            return RedirectToAction("Index");


        }




        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
