using FootBallManager.Data;
using FootBallManager.Models;
using FootBallManager.Services.Players;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;

namespace FootBallManager.Controllers
{

    public class PlayersController(ApplicationDbContext _context,IPlayerService playerService) : Controller
    {


        // GET: Players
        [Authorize(Roles = "Administrator,Manager,Player")]
        public async Task<IActionResult> Index()
        {
            var allPlayersVM=await playerService.GetAllPlayers();
                                        
            

            return View(allPlayersVM);
        }

        // GET: Players/Details/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var playerVM = await playerService.GetPlayer(id);

            return View(playerVM);
        }

        // GET: Players/Create
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create()
        {

            var playerCreateVM = await playerService.GetCreatePlayerPage1();

            return View(playerCreateVM);
        }

        // POST: Players/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create(PlayerCreateVM playerPage1VM)
        {
            /*AllTeams and AllPositions will be null after post.if we need them in the view again, we have to populate them again.*/

            if (!ModelState.IsValid)
            {
                var playerCreateVM = await playerService.GetCreatePlayerPage1();

                return View(playerCreateVM);
            }

            var playerPage2VM=await playerService.GetCreatePlayerPage2(playerPage1VM);


            /*Keep that line in the controller, because TempData is part of the web framework — it’s meant for passing info between pages.*/
            TempData["PlayerVM"] = JsonConvert.SerializeObject(playerPage2VM);


            return View("Create2", playerPage2VM);
        }


     


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Create2(PlayerCreateVM playerVM)
        {

            bool contractsAreValid=PlayerContractErrorHandling(playerVM);

            if (contractsAreValid == false)
            {

                return View(playerVM); // Show errors only for contracts
            }

            /*--------------------------------------------------------------------------------*/

            var mainForm = JsonConvert.DeserializeObject<PlayerCreateVM>(
                          TempData["PlayerVM"].ToString()
                      );

            await playerService.CreatePlayer(playerVM, mainForm);

            return RedirectToAction(nameof(Index));



        }




        // GET: Players/Edit/5
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var playerEditVM=await playerService.GetEditPlayerPage1(id);


          
            return View(playerEditVM);
        }

        // POST: Players/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int id, PlayerEditVM playerEditVM)
        {
            if (id != playerEditVM.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid) 
            {
                
                var playerEditVM2 = await playerService.GetEditPlayerPage1(id);

                return View(playerEditVM2);

            }

           var playerEditPage2VM=await playerService.GetEditPlayerPage2(id,playerEditVM);


            TempData["PlayerEditVM"] = JsonConvert.SerializeObject(playerEditPage2VM);

            return View("Edit2", playerEditPage2VM);
        }




        // POST: Players/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit2(int id, PlayerEditVM playerEditVM)
        {
            bool contractsAreValid = PlayerContractErrorHandling(playerEditVM);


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


                await playerService.EditPlayer(id, playerEditVM, mainForm);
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
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var playerVM = await playerService.GetPlayer(id);

            return View(playerVM);
        }

        // POST: Players/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await playerService.RemovePlayer(id);

            return RedirectToAction(nameof(Index));
        }

    

        private bool PlayerExists(int id)
        {
            return _context.Players.Any(e => e.Id == id);
        }

        private bool PlayerContractErrorHandling(PlayerCreateVM playerVM) 
        {
            //Error handling should be in controller because it is not part of business logic,it is about communicating with the UI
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

            return contractsAreValid;

           

           
        }
    }
}
