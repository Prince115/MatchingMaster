using Inventory.Domain.Entities;
using Inventory.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Inventory.Web.Filters;
using Inventory.Domain.Constants;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Web.Pages.Admin.Categories;

[Authorize]
[RequirePermission(AppModules.Category, "Edit")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public CreateModel(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public Category Item { get; set; } = new Category();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(IFormFile? image)
    {
        if (!ModelState.IsValid)
            return Page();

        if (image != null && image.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads", "categories");
            Directory.CreateDirectory(uploads);
            var ext = Path.GetExtension(image.FileName);
            var fileName = $"cat_{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploads, fileName);
            using (var fs = System.IO.File.Create(filePath))
            {
                await image.CopyToAsync(fs);
            }
            Item.ImageFileName = fileName;
        }

        _db.Categories.Add(Item);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Category created.";
        return RedirectToPage("Index");
    }
}
