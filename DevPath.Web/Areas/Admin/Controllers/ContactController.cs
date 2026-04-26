using DevPath.Services.Interfaces;
using DevPath.Web.Filters;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
[AdminAuthFilter] // <--- This locks the whole controller!
public class ContactController : Controller
{
    private readonly IContactService _contactService;
    public ContactController(IContactService contactService) => _contactService = contactService;

    public async Task<IActionResult> Index()
    {
        var messages = await _contactService.GetAllMessagesAsync();
        return View(messages);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _contactService.DeleteMessageAsync(id);
        return RedirectToAction(nameof(Index));
    }
}