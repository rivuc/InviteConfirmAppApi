using ConfirmationAppApi.DTOs;
using ConfirmationAppApi.Models;

namespace ConfirmationAppApi.Services
{
    public interface IInviteService
    {
        Task<IEnumerable<Invite>> GetAllInvitesAsync();
        public Task<Invite> GetByIdAsync(string id);
        public Task UpdateAsync(string Id, UpdateInviteRequest request);

    }
}
