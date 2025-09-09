using FootBallManager.Data;
using FootBallManager.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace FootBallManager.Services.Players
{
    public class PlayerService : IPlayerService
    {
        private readonly ApplicationDbContext _context;

        public PlayerService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<PlayerReadOnlyVM>> GetAllPlayers()
        {
            var playersVM = await _context.Players.Select(player => new PlayerReadOnlyVM
            {
                Id = player.Id,
                Name = player.Name,
                Age = player.Age,
                Height = player.Height,
                Weight = player.Weight,
                SelectedNationality = player.Nationality.Name,

                SelectedPositions = player.Positions.Select(p => p.Name).ToList(),

                PlayerContracts = player.PlayerContracts.Select(pc => new PlayerContractVM
                {
                    Id = pc.Id,
                    TeamId = pc.TeamId,
                    TeamName = pc.Team != null ? pc.Team.Name : string.Empty,
                    IsCurrent = pc.IsCurrent,
                    JerseyNumber = pc.JerseyNumber,
                    Salary = pc.Salary
                }).ToList(),



            }).ToListAsync();


            return playersVM;
        }

        public async Task<PlayerReadOnlyVM> GetPlayer(int? id)
        {

            var player = await _context.Players
                .Include(p => p.Nationality)
                .Include(p => p.Positions)
                .Include(p => p.PlayerContracts)
                .ThenInclude(pc => pc.Team)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (player == null)
            {
                throw new KeyNotFoundException("Player not found");

            }


            PlayerReadOnlyVM playerVM = new PlayerReadOnlyVM
            {
                Id = player.Id,
                Name = player.Name,
                Age = player.Age,
                Height = player.Height,
                Weight = player.Weight,
                SelectedNationality = player.Nationality.Name,

                SelectedPositions = player.Positions.Select(p => p.Name).ToList(),

                PlayerContracts = player.PlayerContracts.Select(pc => new PlayerContractVM
                {
                    Id = pc.Id,
                    TeamId = pc.TeamId,
                    TeamName = pc.Team != null ? pc.Team.Name : string.Empty,
                    IsCurrent = pc.IsCurrent,
                    JerseyNumber = pc.JerseyNumber,
                    Salary = pc.Salary
                }).ToList(),

            };

            return playerVM;

        }

        public async Task<PlayerCreateVM> GetCreatePlayerPage1()
        {
            var playerCreateVM = new PlayerCreateVM
            {
                AllNationalities = new SelectList(await _context.Nationalities.ToListAsync(), "Id", "Name"),

                AllPositions = await _context.Positions.Select(p => new PositionVM
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToListAsync(),
                AllTeams = await _context.Teams.Select(t => new TeamVM
                {
                    Id = t.Id,
                    Name = t.Name
                })
               .ToListAsync()
            };

            return playerCreateVM;

        }

        public async Task<PlayerCreateVM> GetCreatePlayerPage2(PlayerCreateVM playerVM)
        {
            int i = 0;


            foreach (int s in playerVM.SelectedTeamsIds)
            {
                var team = await _context.Teams.FirstOrDefaultAsync(t => t.Id == playerVM.SelectedTeamsIds[i]);
                var teamName = team?.Name ?? string.Empty;

                playerVM.PlayerContracts.Add(new PlayerContractVM
                {
                    TeamId = playerVM.SelectedTeamsIds[i],
                    TeamName =  teamName,
                    IsCurrent = false,
                    JerseyNumber = 0,
                    Salary = 0
                });
                i++;

            }
            return playerVM;
        }
        public async Task CreatePlayer(PlayerCreateVM playerVM, PlayerCreateVM? mainForm)
        {
            mainForm.PlayerContracts = playerVM.PlayerContracts;




            _context.Players.Add(new Player
            {
                Name = mainForm.Name,
                Age = mainForm.Age,
                Height = mainForm.Height,
                Weight = mainForm.Weight,
                NationalityId = mainForm.SelectedNationalityId,
                Positions = _context.Positions.Where(p => mainForm.SelectedPositionsIds.Contains(p.Id)).ToList(),
                PlayerContracts = mainForm.PlayerContracts.Select(pc => new PlayerContract
                {
                    TeamId = pc.TeamId,
                    IsCurrent = pc.IsCurrent,
                    JerseyNumber = pc.JerseyNumber,
                    Salary = pc.Salary,
                }).ToList()
            });
            await _context.SaveChangesAsync();
        }

        public async Task<PlayerEditVM> GetEditPlayerPage1(int? id) 
        {
            //.Include() is specifically for those with relationships—especially navigation properties in Entity Framework.
            // you need it even if you are just retrieving the ids

            //FirstOrDefaultAsync-if no match is found return null
            var player = await _context.Players
                .Include(p => p.Positions)
                .Include(p => p.PlayerContracts)
                .ThenInclude(pc => pc.Team)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (player == null)
            {
                throw new KeyNotFoundException("Player not found");

            }


            PlayerEditVM playerEditVM = new PlayerEditVM
            {

                Id = player.Id,
                Name = player.Name,
                Age = player.Age,
                Height = player.Height,
                Weight = player.Weight,
                AllNationalities = new SelectList(await _context.Nationalities.ToListAsync(), "Id", "Name", player.NationalityId),
                AllPositions = await _context.Positions.Select(p => new PositionVM
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToListAsync(),
                AllTeams = await _context.Teams.Select(t => new TeamVM
                {
                    Id = t.Id,
                    Name = t.Name
                }).ToListAsync(),
                OldSelectedPositionsIds = player.Positions.Select(p => p.Id).ToList(),
                OldSelectedTeamsIds = player.PlayerContracts.Select(pc => pc.TeamId).ToList(),


            };

            return playerEditVM;


        }

        public async Task<PlayerEditVM> GetEditPlayerPage2(int? id,PlayerEditVM playerEditVM) 
        {
            var player = await _context.Players
            .Include(p => p.PlayerContracts)
            .ThenInclude(pc => pc.Team)
            .FirstOrDefaultAsync(p => p.Id == id);

            playerEditVM.PlayerContracts = player.PlayerContracts.Select(p => new PlayerContractVM
            {
                Id = p.Id,
                TeamId = p.TeamId,
                TeamName = p.Team != null ? p.Team.Name : string.Empty,
                IsCurrent = p.IsCurrent,
                JerseyNumber = p.JerseyNumber,
                Salary = p.Salary


            }).ToList();

            //We only keep those teams that match the selectedteams
            playerEditVM.PlayerContracts = playerEditVM.PlayerContracts.Where(p => playerEditVM.SelectedTeamsIds.Contains(p.TeamId)).ToList();

            //Remove those teams that already exists from the SelectedTeams to retrieve the new teams added
            var additionalTeamIds = playerEditVM.SelectedTeamsIds.Except(playerEditVM.PlayerContracts.Select(pc => pc.TeamId)).ToList();

            //Create new playercontracts for the new teams
            foreach (var teamId in additionalTeamIds)
            {
                playerEditVM.PlayerContracts.Add(new PlayerContractVM
                {
                    TeamId = teamId,
                    TeamName = _context.Teams.FirstOrDefault(t => t.Id == teamId)?.Name ?? string.Empty,
                    IsCurrent = false,
                    JerseyNumber = 0,
                    Salary = 0
                });
            }

            return playerEditVM;


        }

        public async Task EditPlayer(int id, PlayerEditVM playerEditVM, PlayerEditVM? mainForm)
        {
            var player = await _context.Players
               .Include(p => p.Positions)
               .Include(p => p.PlayerContracts)
               .FirstOrDefaultAsync(p => p.Id == id);



            player.Name = mainForm.Name;
            player.Age = mainForm.Age;
            player.Height = mainForm.Height;
            player.Weight = mainForm.Weight;
            player.NationalityId = mainForm.SelectedNationalityId;
            player.PlayerContracts = playerEditVM.PlayerContracts.Select(pc => new PlayerContract
            {
                Id = pc.Id,
                TeamId = pc.TeamId,
                IsCurrent = pc.IsCurrent,
                JerseyNumber = pc.JerseyNumber,
                Salary = pc.Salary,
            }).ToList();
            player.Positions.Clear();
            foreach (var posId in mainForm.SelectedPositionsIds)
            {
                var position = await _context.Positions.FirstOrDefaultAsync(p => p.Id == posId);
                if (position != null)
                {
                    player.Positions.Add(position);
                }
            }

            await _context.SaveChangesAsync();
        }

        public async Task RemovePlayer(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player != null)
            {
                _context.Players.Remove(player);
            }

            await _context.SaveChangesAsync();
        }

    }
}
