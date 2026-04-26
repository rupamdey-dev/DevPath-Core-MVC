using DevPath.Models;

namespace DevPath.Services.Interfaces
{
    public interface IContactService
    {
        Task<IEnumerable<ContactMessage>> GetAllMessagesAsync();
        Task DeleteMessageAsync(int id);
        Task SaveMessageAsync(ContactMessage message);
    }
}