using ConfirmationAppApi.DTOs;
using ConfirmationAppApi.Models;

namespace ConfirmationAppApi.DataAccess
{
    public interface IInviteRepository
    {
        Task<IEnumerable<Invite>> GetAllAsync();
        Task<Invite> GetByIdAsync(string id);
        Task<Invite> SaveAsync();
        Task UpdateAsync(string Id, UpdateInviteRequest request);
    }
}
