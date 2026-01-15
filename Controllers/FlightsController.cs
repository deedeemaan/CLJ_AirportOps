using CLJ_AirportOps.Data;
using CLJ_AirportOps.Models;
using CLJ_AirportOps.Models.ML;
using CLJ_AirportOps.Models.ViewModels;
using CLJ_AirportOps.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace CLJ_AirportOps.Controllers
{
    public class FlightsController : Controller
    {
        private readonly AirportDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly GateGrpcClient _gateGrpc;

        public FlightsController(
            AirportDbContext context,
            IHttpClientFactory httpClientFactory,
            GateGrpcClient gateGrpc)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _gateGrpc = gateGrpc;
        }

        // INDEX (Filtrare + Sortare)
        public async Task<IActionResult> Index(
            int? airlineId,
            string? status,
            bool onlyDelayed,
            DateTime? dateFrom,
            DateTime? dateTo,
            string? sortOrder)
        {
            var query = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Aircraft)
                .Include(f => f.Gate)
                    .ThenInclude(g => g.Terminal)
                .AsQueryable();

            // filtre
            if (airlineId.HasValue)
                query = query.Where(f => f.AirlineId == airlineId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(f => f.Status == status);

            if (onlyDelayed)
                query = query.Where(f => (f.DelayMinutes ?? 0) > 0);

            if (dateFrom.HasValue)
                query = query.Where(f => f.ScheduledTime >= dateFrom.Value.Date);

            if (dateTo.HasValue)
            {
                var end = dateTo.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(f => f.ScheduledTime <= end);
            }

            // sortare
            query = sortOrder switch
            {
                "time_asc" => query.OrderBy(f => f.ScheduledTime),
                "time_desc" => query.OrderByDescending(f => f.ScheduledTime),

                "delay_asc" => query.OrderBy(f => f.DelayMinutes ?? 0),
                "delay_desc" => query.OrderByDescending(f => f.DelayMinutes ?? 0),

                "dest_asc" => query.OrderBy(f => f.Destination),
                "dest_desc" => query.OrderByDescending(f => f.Destination),

                _ => query.OrderByDescending(f => f.ScheduledTime)
            };

            var vm = new FlightsIndexVM
            {
                Flights = await query.ToListAsync(),

                AirlineId = airlineId,
                Status = status,
                OnlyDelayed = onlyDelayed,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortOrder = sortOrder,

                Airlines = new SelectList(
                    await _context.Airlines.OrderBy(a => a.Name).ToListAsync(),
                    "AirlineId", "Name", airlineId),

                Statuses = new SelectList(new[]
                {
                    "Scheduled", "Boarding", "Delayed", "Departed", "Completed"
                }, status)
            };

            return View(vm);
        }

        // DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Gate)
                    .ThenInclude(g => g.Terminal)
                .FirstOrDefaultAsync(m => m.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            PopulateCreateDropdowns();
            return View();
        }

        // CREATE (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FlightId,FlightNumber,Destination,ScheduledTime,Status,DelayMinutes,AirlineId,AircraftId,GateId")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flight);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            PopulateCreateDropdowns(flight.AirlineId, flight.AircraftId, flight.GateId);
            return View(flight);
        }

        // EDIT (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            ViewBag.AirlineId = new SelectList(_context.Airlines.OrderBy(a => a.Name), "AirlineId", "Name", flight.AirlineId);
            ViewBag.AircraftId = new SelectList(_context.Aircraft.OrderBy(a => a.Model), "AircraftId", "Model", flight.AircraftId);
            ViewBag.GateId = new SelectList(_context.Gates.OrderBy(g => g.Code), "GateId", "Code", flight.GateId);

            return View(flight);
        }

        // EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FlightId,FlightNumber,Destination,ScheduledTime,Status,DelayMinutes,AirlineId,AircraftId,GateId")] Flight flight)
        {
            if (id != flight.FlightId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flight);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlightExists(flight.FlightId)) return NotFound();
                    throw;
                }
            }

            ViewBag.AirlineId = new SelectList(_context.Airlines.OrderBy(a => a.Name), "AirlineId", "Name", flight.AirlineId);
            ViewBag.AircraftId = new SelectList(_context.Aircraft.OrderBy(a => a.Model), "AircraftId", "Model", flight.AircraftId);
            ViewBag.GateId = new SelectList(_context.Gates.OrderBy(g => g.Code), "GateId", "Code", flight.GateId);

            return View(flight);
        }

        // DELETE (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Gate)
                .FirstOrDefaultAsync(m => m.FlightId == id);

            if (flight == null) return NotFound();

            return View(flight);
        }

        // DELETE (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight != null)
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool FlightExists(int id) => _context.Flights.Any(e => e.FlightId == id);

        // ML REST: Predict Delay
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PredictDelay(int id)
        {
            var flight = await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Aircraft)
                .Include(f => f.Gate)
                .FirstOrDefaultAsync(f => f.FlightId == id);

            if (flight == null) return NotFound();

            var client = _httpClientFactory.CreateClient("MLApi");

            var req = new DelayPredictRequest
            {
                AirlineId = flight.AirlineId,
                AircraftId = flight.AircraftId,
                GateId = flight.GateId,
                Destination = flight.Destination,
                ScheduledTime = flight.ScheduledTime
            };

            var resp = await client.PostAsJsonAsync("/api/delay/predict", req);

            if (!resp.IsSuccessStatusCode)
            {
                TempData["PredictionError"] = $"ML API error: {(int)resp.StatusCode}";
                return RedirectToAction(nameof(Details), new { id });
            }

            var prediction = await resp.Content.ReadFromJsonAsync<DelayPredictResponse>();

            TempData["PredictedDelayMinutes"] = prediction?.PredictedDelayMinutes.ToString("0.0");
            TempData["PredictionInfo"] = prediction?.ModelInfo;
            TempData["PredictionIsDelayed"] = prediction?.IsDelayed == true ? "true" : "false";

            return RedirectToAction(nameof(Details), new { id });
        }

        // gRPC: Suggest Gate (pentru Create)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SuggestGateForCreate(
            Flight flight,
            int terminalId,
            bool isInternational)
        {
            var reply = await _gateGrpc.SuggestGateAsync(
                terminalId,
                isInternational,
                flight.ScheduledTime);

            TempData["GateSuggestionMsg"] = reply.Message;
            TempData["SuggestedGateId"] = reply.GateId;

            flight.GateId = reply.GateId;

            PopulateCreateDropdowns(
                selectedAirlineId: flight.AirlineId,
                selectedAircraftId: flight.AircraftId,
                selectedGateId: reply.GateId,
                selectedTerminalId: terminalId
            );

            return View("Create", flight);
        }


        // Helper: populate dropdowns pentru Create
        private void PopulateCreateDropdowns(
            int? selectedAirlineId = null,
            int? selectedAircraftId = null,
            int? selectedGateId = null,
            int? selectedTerminalId = null)
        {
            ViewBag.AirlineId = new SelectList(_context.Airlines.OrderBy(a => a.Name), "AirlineId", "Name", selectedAirlineId);
            ViewBag.AircraftId = new SelectList(_context.Aircraft.OrderBy(a => a.Model), "AircraftId", "Model", selectedAircraftId);
            ViewBag.GateId = new SelectList(_context.Gates.OrderBy(g => g.Code), "GateId", "Code", selectedGateId);
            ViewBag.TerminalId = new SelectList(_context.Terminals.OrderBy(t => t.Name), "TerminalId", "Name", selectedTerminalId);
        }
    }
}
