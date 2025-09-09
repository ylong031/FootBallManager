using FootBallManager.Models;

namespace FootBallManager.Services.Players
{
    public interface IPlayerService
    {
        Task CreatePlayer(PlayerCreateVM playerVM, PlayerCreateVM? mainForm);
        Task EditPlayer(int id, PlayerEditVM playerEditVM, PlayerEditVM? mainForm);
        Task<List<PlayerReadOnlyVM>> GetAllPlayers();
        Task<PlayerCreateVM> GetCreatePlayerPage1();
        Task<PlayerCreateVM> GetCreatePlayerPage2(PlayerCreateVM playerVM);
        Task<PlayerEditVM> GetEditPlayerPage1(int? id);
        Task<PlayerEditVM> GetEditPlayerPage2(int? id, PlayerEditVM playerEditVM);
        Task<PlayerReadOnlyVM> GetPlayer(int? id);
        Task RemovePlayer(int id);
    }
}