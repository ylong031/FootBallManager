using FootBallManager.Data;
using FootBallManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace FootBallManager.Controllers
{
    public class PlayersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlayersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Players
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Players
                                        .Include(p => p.Nationality)
                                        .Include(p=>p.Positions)
                                        .Include(p=>p.PlayerContracts)
                                        .ThenInclude(pc=>pc.Team);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Players/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var player = await _context.Players
                .Include(p => p.Nationality)
                .Include(p => p.Positions)
                .Include(p => p.PlayerContracts)
                .ThenInclude(pc => pc.Team)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (player == null)
            {
                return NotFound();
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

     

            return View(playerVM);
        }

        // GET: Players/Create
        public async Task<IActionResult> Create()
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

            return View(playerCreateVM);
        }

        // POST: Players/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlayerCreateVM playerVM)
        {
            /*AllTeams and AllPositions will be null after post.if we need them in the view again, we have to populate them again.*/

            if (!ModelState.IsValid)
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
                return View(playerCreateVM);
            }


            int i = 0;
           foreach(int s in playerVM.SelectedTeamsIds) 
           {
                playerVM.PlayerContracts.Add(new PlayerContractVM
                {
                    TeamId = playerVM.SelectedTeamsIds[i],
                    TeamName=_context.Teams.FirstOrDefault(t => t.Id == playerVM.SelectedTeamsIds[i])?.Name ?? string.Empty,
                    IsCurrent = false,
                    JerseyNumber = 0,
                    Salary = 0
                });
                i++;

            }

            TempData["PlayerVM"] = JsonConvert.SerializeObject(playerVM);
         

            return RedirectToAction("Create2");
        }


        public async Task<IActionResult> Create2()
        {

            if (TempData["PlayerVM"] == null)
                return RedirectToAction("Create");


            //deserializing(reading) from TempData means it will get deleted unless you call .keep()
            var playerVM = JsonConvert.DeserializeObject<PlayerCreateVM>(
                TempData["PlayerVM"].ToString()
            );

            TempData.Keep("PlayerVM");
            return View(playerVM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create2(PlayerCreateVM playerVM)
        {

            // Validating PlayerContracts separately
            bool contractsAreValid = true;

            for (int i = 0; i < playerVM.PlayerContracts.Count; i++)
            {
                var contract = playerVM.PlayerContracts[i];
                var context = new ValidationContext(contract);
                var results = new List<ValidationResult>();

                if (!Validator.TryValidateObject(contract, context, results, true))
                {
                    contractsAreValid = false;

                    foreach (var validationResult in results)
                    {
                        foreach (var memberName in validationResult.MemberNames)
                        {
                            string key = $"PlayerContracts[{i}].{memberName}";
                            ModelState.AddModelError(key, validationResult.ErrorMessage);
                        }
                    }
                }
            }

            if (!contractsAreValid)
            {
                
                return View(playerVM); // Show errors only for contracts
            }


            /*--------------------------------------------------------------------------------*/

            var mainForm = JsonConvert.DeserializeObject<PlayerCreateVM>(
                          TempData["PlayerVM"].ToString()
                      );


            mainForm.PlayerContracts = playerVM.PlayerContracts;

            /*--------------------------------------------------------------------------------*/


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
                return RedirectToAction(nameof(Index));
            

          
        }


        // GET: Players/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //.Include() is specifically for those with relationships—especially navigation properties in Entity Framework.
            // you need it even if you are just retrieving the ids
            var player = await _context.Players
                .Include(p => p.Positions)
                .Include(p=>p.PlayerContracts)
                .ThenInclude(pc=>pc.Team)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (player == null)
            {
                return NotFound();
            }

          
            PlayerEditVM playerEditVM = new PlayerEditVM
            {
               
                Id=player.Id,
                Name=player.Name,
                Age=player.Age,
                Height=player.Height,
                Weight=player.Weight,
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


          
            return View(playerEditVM);
        }

        // POST: Players/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlayerEditVM playerEditVM)
        {
            if (id != playerEditVM.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid) 
            {
                var player2 = await _context.Players
              .Include(p => p.Positions)
              .Include(p => p.PlayerContracts)
              .ThenInclude(pc => pc.Team)
              .FirstOrDefaultAsync(p => p.Id == id);

                if (player2 == null)
                {
                    return NotFound();
                }
                playerEditVM.AllNationalities = new SelectList(await _context.Nationalities.ToListAsync(), "Id", "Name", playerEditVM.SelectedNationalityId);
                playerEditVM.AllPositions = await _context.Positions.Select(p => new PositionVM
                {
                    Id = p.Id,
                    Name = p.Name
                }).ToListAsync();
                playerEditVM.AllTeams = await _context.Teams.Select(t => new TeamVM
                {
                    Id = t.Id,
                    Name = t.Name
                }).ToListAsync();
                playerEditVM.OldSelectedPositionsIds = player2.Positions.Select(p => p.Id).ToList();
                playerEditVM.OldSelectedTeamsIds = player2.PlayerContracts.Select(pc => pc.TeamId).ToList();
                return View(playerEditVM);

            }
                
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

            //remove those teams that already exists from the SelectedTeams to retrieve the new teams added
            var additionalTeamIds = playerEditVM.SelectedTeamsIds.Except(playerEditVM.PlayerContracts.Select(pc => pc.TeamId)).ToList();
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


            TempData["PlayerEditVM"] = JsonConvert.SerializeObject(playerEditVM);

            return View("Edit2", playerEditVM);
        }




        // POST: Players/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit2(int id, PlayerEditVM playerEditVM)
        {
            // Validating PlayerContracts separately
            bool contractsAreValid = true;

            for (int i = 0; i < playerEditVM.PlayerContracts.Count; i++)
            {
                var contract = playerEditVM.PlayerContracts[i];
                var context = new ValidationContext(contract);
                var results = new List<ValidationResult>();

                if (!Validator.TryValidateObject(contract, context, results, true))
                {
                    contractsAreValid = false;

                    foreach (var validationResult in results)
                    {
                        foreach (var memberName in validationResult.MemberNames)
                        {
                            string key = $"PlayerContracts[{i}].{memberName}";
                            ModelState.AddModelError(key, validationResult.ErrorMessage);
                        }
                    }
                }
            }

        
            if (!contractsAreValid)
            {

                return View(playerEditVM); // Show errors only for contracts
            }


            if (id != playerEditVM.Id)
            {
                return NotFound();
            }

       
            try
            {
                var mainForm = JsonConvert.DeserializeObject<PlayerEditVM>(
                              TempData["PlayerEditVM"].ToString()
                          );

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


            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(playerEditVM.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Players/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var player = await _context.Players
                .Include(p => p.Nationality)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (player == null)
            {
                return NotFound();
            }

            return View(player);
        }

        // POST: Players/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var player = await _context.Players.FindAsync(id);
            if (player != null)
            {
                _context.Players.Remove(player);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PlayerExists(int id)
        {
            return _context.Players.Any(e => e.Id == id);
        }
    }
}
