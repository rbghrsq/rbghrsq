using IpoFormPrinting.Data;
using IpoFormPrinting.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IpoFormPrinting.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Clients (List & Search Clients)
        public async Task<IActionResult> Index(
            string? mstCod,
            string? mainGrp,
            string? subGrp,
            string? cliNam,
            string? panNo,
            string? dematNo,
            string? mobNo,
            string? city,
            string? bank,
            string? upiId)
        {
            // 1. Distinct MainGrp dropdown values
            var mainGroups = await _context.Clients
                .Where(c => c.MainGrp != null && c.MainGrp.Trim() != "")
                .Select(c => c.MainGrp!.Trim())
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            // 2. Distinct SubGrp dropdown values (narrowed to MainGrp if selected)
            var subGrpQuery = _context.Clients
                .Where(c => c.SubGrp != null && c.SubGrp.Trim() != "");

            if (!string.IsNullOrWhiteSpace(mainGrp))
            {
                var trimmedMain = mainGrp.Trim();
                subGrpQuery = subGrpQuery.Where(c => c.MainGrp != null && c.MainGrp.Trim() == trimmedMain);
            }

            var subGroups = await subGrpQuery
                .Select(c => c.SubGrp!.Trim())
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            ViewData["MainGrpList"] = new SelectList(mainGroups, mainGrp?.Trim());
            ViewData["SubGrpList"] = new SelectList(subGroups, subGrp?.Trim());

            // Preserve text input filter values
            ViewData["MstCodFilter"] = mstCod;
            ViewData["CliNamFilter"] = cliNam;
            ViewData["PanNoFilter"] = panNo;
            ViewData["DematNoFilter"] = dematNo;
            ViewData["MobNoFilter"] = mobNo;
            ViewData["CityFilter"] = city;
            ViewData["BankFilter"] = bank;
            ViewData["UpiIdFilter"] = upiId;

            // 3. Apply combined column-wise filters
            var query = _context.Clients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(mstCod))
            {
                var trimmedCode = mstCod.Trim();
                query = query.Where(c => c.MstCod != null && c.MstCod.ToString()!.Contains(trimmedCode));
            }

            if (!string.IsNullOrWhiteSpace(mainGrp))
                query = query.Where(c => c.MainGrp != null && c.MainGrp.Trim() == mainGrp.Trim());

            if (!string.IsNullOrWhiteSpace(subGrp))
                query = query.Where(c => c.SubGrp != null && c.SubGrp.Trim() == subGrp.Trim());

            if (!string.IsNullOrWhiteSpace(cliNam))
                query = query.Where(c => c.CliNam != null && c.CliNam.Contains(cliNam.Trim()));

            if (!string.IsNullOrWhiteSpace(panNo))
                query = query.Where(c => c.PanNo != null && c.PanNo.Contains(panNo.Trim()));

            if (!string.IsNullOrWhiteSpace(dematNo))
                query = query.Where(c => c.DematNo != null && c.DematNo.Contains(dematNo.Trim()));

            if (!string.IsNullOrWhiteSpace(mobNo))
                query = query.Where(c => c.MobNo != null && c.MobNo.Contains(mobNo.Trim()));

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(c => c.City != null && c.City.Contains(city.Trim()));

            if (!string.IsNullOrWhiteSpace(bank))
                query = query.Where(c =>
                    (c.Bank != null && c.Bank.Contains(bank.Trim())) ||
                    (c.BankAcNo != null && c.BankAcNo.Contains(bank.Trim())));

            if (!string.IsNullOrWhiteSpace(upiId))
                query = query.Where(c => c.UpiId != null && c.UpiId.Contains(upiId.Trim()));

            return View(await query.ToListAsync());
        }

        // GET: /Clients/Create
        public async Task<IActionResult> Create()
        {
            decimal maxMstCod = await _context.Clients.MaxAsync(c => (decimal?)c.MstCod) ?? 0;

            var model = new Client
            {
                MstCod = maxMstCod + 1
            };

            await PopulateClientDropdownsAsync();
            return View(model);
        }
        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            if (!client.MstCod.HasValue || client.MstCod.Value <= 0)
            {
                decimal maxMstCod = await _context.Clients.MaxAsync(c => (decimal?)c.MstCod) ?? 0;
                client.MstCod = maxMstCod + 1;
                ModelState.Remove("MstCod");
            }
            else
            {
                bool isDuplicate = await _context.Clients.AnyAsync(c => c.MstCod == client.MstCod);
                if (isDuplicate)
                {
                    ModelState.AddModelError("MstCod", $"Master Code {client.MstCod} already exists. Duplicate is not allowed.");
                }
            }

            if (ModelState.IsValid)
            {
                client.MainGrp = client.MainGrp?.Trim();
                client.SubGrp = client.SubGrp?.Trim();
                client.City = client.City?.Trim();
                client.Bank = client.Bank?.Trim();
                client.BankBr = client.BankBr?.Trim();
                client.BankLocation = client.BankLocation?.Trim();

                _context.Add(client);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Client created successfully with Master Code {client.MstCod}.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateClientDropdownsAsync(client);
            return View(client);
        }

        // POST: Clients/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null) return NotFound();

            var client = await _context.Clients.FindAsync(id);
            if (client == null) return NotFound();

            if (!client.MstCod.HasValue || client.MstCod.Value <= 0)
            {
                decimal maxMstCod = await _context.Clients.MaxAsync(c => (decimal?)c.MstCod) ?? 0;
                client.MstCod = maxMstCod + 1;
            }

            await PopulateClientDropdownsAsync(client);
            return View(client);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, Client client)
        {
            if (id != client.Id) return NotFound();

            if (!client.MstCod.HasValue || client.MstCod.Value <= 0)
            {
                decimal maxMstCod = await _context.Clients.MaxAsync(c => (decimal?)c.MstCod) ?? 0;
                client.MstCod = maxMstCod + 1;
                ModelState.Remove("MstCod");
            }
            else
            {
                bool isDuplicate = await _context.Clients
                    .AnyAsync(c => c.MstCod == client.MstCod && c.Id != client.Id);

                if (isDuplicate)
                {
                    ModelState.AddModelError("MstCod", $"Master Code {client.MstCod} is already assigned to another client.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    client.MainGrp = client.MainGrp?.Trim();
                    client.SubGrp = client.SubGrp?.Trim();
                    client.City = client.City?.Trim();
                    client.Bank = client.Bank?.Trim();
                    client.BankBr = client.BankBr?.Trim();
                    client.BankLocation = client.BankLocation?.Trim();

                    _context.Update(client);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Client updated successfully (Master Code: {client.MstCod}).";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Clients.AnyAsync(e => e.Id == client.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateClientDropdownsAsync(client);
            return View(client);
        }        // GET: /Clients/Edit/5


        // POST: /Clients/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(decimal id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Client deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMultiple(List<decimal> selectedClients)
        {
            if (selectedClients == null || !selectedClients.Any())
            {
                TempData["ErrorMessage"] = "Please select at least one client to delete.";
                return RedirectToAction(nameof(Index));
            }

            var clientsToDelete = await _context.Clients
                .Where(c => selectedClients.Contains(c.Id))
                .ToListAsync();

            if (clientsToDelete.Any())
            {
                _context.Clients.RemoveRange(clientsToDelete);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{clientsToDelete.Count} client(s) deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateGroupDropdownsAsync(string? selectedMainGrp = null, string? selectedSubGrp = null)
        {
            var mainGroups = await _context.Clients
                .Where(c => c.MainGrp != null && c.MainGrp.Trim() != "")
                .Select(c => c.MainGrp!.Trim())
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            var subGroups = await _context.Clients
                .Where(c => c.SubGrp != null && c.SubGrp.Trim() != "")
                .Select(c => c.SubGrp!.Trim())
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            ViewData["MainGrpList"] = new SelectList(mainGroups, selectedMainGrp?.Trim());
            ViewData["SubGrpList"] = new SelectList(subGroups, selectedSubGrp?.Trim());
        }
        private async Task PopulateClientDropdownsAsync(Client? client = null)
        {
            var mainGroups = await _context.Clients
                .Where(c => c.MainGrp != null && c.MainGrp.Trim() != "")
                .Select(c => c.MainGrp!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var subGroups = await _context.Clients
                .Where(c => c.SubGrp != null && c.SubGrp.Trim() != "")
                .Select(c => c.SubGrp!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var cities = await _context.Clients
                .Where(c => c.City != null && c.City.Trim() != "")
                .Select(c => c.City!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var banks = await _context.Clients
                .Where(c => c.Bank != null && c.Bank.Trim() != "")
                .Select(c => c.Bank!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var bankBranches = await _context.Clients
                .Where(c => c.BankBr != null && c.BankBr.Trim() != "")
                .Select(c => c.BankBr!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            var bankLocations = await _context.Clients
                .Where(c => c.BankLocation != null && c.BankLocation.Trim() != "")
                .Select(c => c.BankLocation!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            ViewData["MainGrpList"] = new SelectList(mainGroups, client?.MainGrp?.Trim());
            ViewData["SubGrpList"] = new SelectList(subGroups, client?.SubGrp?.Trim());
            ViewData["CityList"] = new SelectList(cities, client?.City?.Trim());
            ViewData["BankList"] = new SelectList(banks, client?.Bank?.Trim());
            ViewData["BankBrList"] = new SelectList(bankBranches, client?.BankBr?.Trim());
            ViewData["BankLocationList"] = new SelectList(bankLocations, client?.BankLocation?.Trim());
        }

    }
}
