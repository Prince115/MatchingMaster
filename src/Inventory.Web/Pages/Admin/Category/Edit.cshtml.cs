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
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;

    public EditModel(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public Category Item { get; set; } = new Category();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(IFormFile? image)
    {
        if (!ModelState.IsValid)
            return Page();

        var item = await _db.Categories.FindAsync(Item.CategoryId);
        if (item == null) return NotFound();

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
            item.ImageFileName = fileName;
        }

        item.Name = Item.Name;
        item.Description = Item.Description;
        item.SortOrder = Item.SortOrder;

        _db.Categories.Update(item);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Category updated.";
        return RedirectToPage("Index");
    }
}
