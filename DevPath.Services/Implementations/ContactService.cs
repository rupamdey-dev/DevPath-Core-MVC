using DevPath.Data;
using DevPath.Models;
using DevPath.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ContactService : IContactService
{
    private readonly ApplicationDbContext _context;
    public ContactService(ApplicationDbContext context) => _context = context;

    public async Task<IEnumerable<ContactMessage>> GetAllMessagesAsync()
        => await _context.ContactMessages.OrderByDescending(m => m.SubmittedAt).ToListAsync();

    public async Task DeleteMessageAsync(int id)
    {
        var msg = await _context.ContactMessages.FindAsync(id);
        if (msg != null) { _context.ContactMessages.Remove(msg); await _context.SaveChangesAsync(); }
    }

    public async Task SaveMessageAsync(ContactMessage message)
    {
        // Force the date right before saving
        message.SubmittedAt = DateTime.Now;

        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();
    }
}