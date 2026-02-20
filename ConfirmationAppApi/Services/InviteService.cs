
using ConfirmationAppApi.DataAccess;
using ConfirmationAppApi.DTOs;
using ConfirmationAppApi.Models;

namespace ConfirmationAppApi.Services
{
    public class InviteService : IInviteService
    {
        private readonly IInviteRepository _repository;
        public InviteService(IInviteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Invite>> GetAllInvitesAsync()
        {
            return await _repository.GetAllAsync();

            //var data = new List<Invite>() { new Invite() };
            //return Task.FromResult<IEnumerable<Invite>>(data);
        }

        public async Task<Invite> GetByIdAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(string Id, UpdateInviteRequest request)
        {
            await _repository.UpdateAsync(Id, request);
        }
    }
}
