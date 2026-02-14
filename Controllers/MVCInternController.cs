using K_assign.BAL;
using K_assign.Models;
using Microsoft.AspNetCore.Mvc;

namespace K_assign.Controllers
{
    public class MVCInternController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly InternHelper _helper;

        // Constructor Injection
        public MVCInternController(IWebHostEnvironment env, InternHelper helper)
        {
            _env = env;
            _helper = helper;
        }

        // ================= GET ALL =================
        public IActionResult GetAll()
        {
            var interns = _helper.FetchAllInterns();
            return View(interns);
        }

        // ================= INSERT (GET) =================
        public IActionResult Insert()
        {
            return View();
        }

        // ================= INSERT (POST) =================
        [HttpPost]
        public IActionResult Insert(InternClass intern)
        {
            if (intern.TopicImageFile != null)
            {
                intern.TopicImage = SaveImage((IFormFile)intern.TopicImageFile);
            }

            _helper.InsertIntern(intern);
            return RedirectToAction("GetAll");
        }

        // ================= UPDATE (GET) =================
        public IActionResult Update(int id)
        {
            var intern = _helper.FetchInternDetails(id);
            return View(intern);
        }

        // ================= UPDATE (POST) =================
       [HttpPost]
public IActionResult Update(InternClass intern)
{
    var existing = _helper.FetchInternDetails(intern.InternId);

    if (existing == null)
        return RedirectToAction("GetAll");

    if (intern.TopicImageFile != null)
    {
        intern.TopicImage = SaveImage(intern.TopicImageFile);
    }
    else
    {
        intern.TopicImage = existing.TopicImage;
    }

    _helper.UpdateExistingIntern(intern);  // ✅ FIXED

    return RedirectToAction("GetAll");
}

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            _helper.DeleteExistingIntern(id);
            return RedirectToAction("GetAll");
        }

        // ================= SAVE IMAGE METHOD =================
        private string SaveImage(IFormFile file)
        {
            string extension = Path.GetExtension(file.FileName);
            string fileName = Guid.NewGuid().ToString() + extension;

            string folder = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                Console.WriteLine("📁 Images folder created.");
            }

            string filePath = Path.Combine(folder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            Console.WriteLine($"📸 New image saved: {fileName}");

            return "/images/" + fileName;
        }

        // ================= DETAILS =================
public IActionResult Details(int id)
{
    var intern = _helper.FetchInternDetails(id);

    if (intern == null)
        return RedirectToAction("GetAll");

    return View(intern);
}

    }
}
