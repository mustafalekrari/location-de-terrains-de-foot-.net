using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using terrain.Data;
using terrain.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Kernel.Colors;

namespace terrain.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReservationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Reservations/MyReservations
        public async Task<IActionResult> MyReservations()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var reservations = await _context.Reservations
                .Include(r => r.Terrain)
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.ReservationDate)
                .ToListAsync();

            return View(reservations);
        }

        // GET: Reservations/Create
        public async Task<IActionResult> Create(int terrainId)
        {
            var terrain = await _context.Terrains.FindAsync(terrainId);
            if (terrain == null)
                return NotFound();

            return RedirectToAction("SelectSlots", new { terrainId });
        }

        // GET: Reservations/SelectSlots
        public async Task<IActionResult> SelectSlots(int terrainId)
        {
            var terrain = await _context.Terrains.FindAsync(terrainId);
            if (terrain == null)
                return NotFound();

            return View(terrain);
        }

        // GET: Reservations/GetAvailableSlots
        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int terrainId, string date)
        {
            if (!DateTime.TryParse(date, out var reservationDate))
                return BadRequest();

            var reservations = await _context.Reservations
                .Where(r => r.TerrainId == terrainId 
                    && r.ReservationDate == reservationDate.Date
                    && r.Status != ReservationStatus.Cancelled)
                .ToListAsync();

            var bookedHours = new HashSet<int>();
            foreach (var res in reservations)
            {
                for (int hour = res.StartTime.Hours; hour < res.EndTime.Hours; hour++)
                {
                    bookedHours.Add(hour);
                }
            }

            var availableHours = Enumerable.Range(8, 14)
                .Where(h => !bookedHours.Contains(h))
                .ToList();

            return Json(new { availableHours });
        }

        // POST: Reservations/ConfirmReservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReservation(int terrainId, string selectedDate, int selectedStartHour, int selectedEndHour)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var terrain = await _context.Terrains.FindAsync(terrainId);
            if (terrain == null)
                return NotFound();

            if (!DateTime.TryParse(selectedDate, out var reservationDate))
                return BadRequest();

            var startTime = new TimeSpan(selectedStartHour, 0, 0);
            var endTime = new TimeSpan(selectedEndHour, 0, 0);

            // Vérifier la disponibilité - charger tous les enregistrements et vérifier en mémoire
            var allReservations = await _context.Reservations
                .Where(r => r.TerrainId == terrainId 
                    && r.ReservationDate == reservationDate.Date
                    && r.Status != ReservationStatus.Cancelled)
                .ToListAsync();

            var conflict = allReservations.FirstOrDefault(r => 
                r.StartTime < endTime && r.EndTime > startTime);

            if (conflict != null)
            {
                return RedirectToAction("SelectSlots", new { terrainId });
            }

            var hours = (endTime - startTime).TotalHours;
            var totalPrice = (decimal)hours * terrain.PricePerHour;

            // Ajouter au panier (session)
            var cart = GetCart();
            cart.Add(new CartItem
            {
                TerrainId = terrainId,
                TerrainName = terrain.Name,
                ReservationDate = reservationDate.Date,
                StartTime = startTime,
                EndTime = endTime,
                TotalPrice = totalPrice
            });
            SaveCart(cart);

            return RedirectToAction("Cart", "Reservations");
        }

        // GET: Reservations/Cart
        public IActionResult Cart()
        {
            var cart = GetCart();
            if (cart == null)
                cart = new List<CartItem>();
            
            ViewBag.Total = cart.Sum(c => c.TotalPrice);
            return View(cart);
        }

        // POST: Reservations/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var cart = GetCart();
            if (!cart.Any())
                return RedirectToAction("Cart");

            foreach (var item in cart)
            {
                var reservation = new Reservation
                {
                    TerrainId = item.TerrainId,
                    UserId = user.Id,
                    ReservationDate = item.ReservationDate,
                    StartTime = item.StartTime,
                    EndTime = item.EndTime,
                    TotalPrice = item.TotalPrice,
                    Status = ReservationStatus.Confirmed
                };

                _context.Reservations.Add(reservation);
            }

            await _context.SaveChangesAsync();
            ClearCart();

            return RedirectToAction("MyReservations");
        }

        // GET: Reservations/Receipt/5
        public async Task<IActionResult> Receipt(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Terrain)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.Id != reservation.UserId && !User.IsInRole("Admin"))
                return Unauthorized();

            return View(reservation);
        }

        // GET: Reservations/DownloadReceipt/5
        public async Task<IActionResult> DownloadReceipt(int? id)
        {
            if (id == null)
                return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Terrain)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user?.Id != reservation.UserId && !User.IsInRole("Admin"))
                return Unauthorized();

            var pdfBytes = GenerateReceiptPdf(reservation);
            return File(pdfBytes, "application/pdf", $"Recu_Reservation_{reservation.Id}.pdf");
        }

        // GET: Reservations/RemoveFromCart/5
        public IActionResult RemoveFromCart(int terrainId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.TerrainId == terrainId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
            return RedirectToAction("Cart");
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove("Cart");
        }

        private byte[] GenerateReceiptPdf(Reservation reservation)
        {
            using (var memoryStream = new MemoryStream())
            {
                var writer = new PdfWriter(memoryStream);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                var titleParagraph = new Paragraph("REÇU DE RÉSERVATION")
                    .SetFontSize(18)
                    .SetBold()
                    .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                    .SetFontColor(new DeviceRgb(64, 64, 64))
                    .SetMarginBottom(20);
                document.Add(titleParagraph);

                document.Add(new Paragraph($"Numéro de réservation: {reservation.Id}").SetFontSize(12).SetBold());
                document.Add(new Paragraph($"Date d'émission: {DateTime.Now:dd/MM/yyyy HH:mm}").SetFontSize(10));
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph("INFORMATIONS CLIENT").SetFontSize(12).SetBold());
                document.Add(new Paragraph($"Nom: {reservation.User?.FirstName} {reservation.User?.LastName}").SetFontSize(10));
                document.Add(new Paragraph($"Email: {reservation.User?.Email}").SetFontSize(10));
                document.Add(new Paragraph($"Téléphone: {reservation.User?.PhoneNumber}").SetFontSize(10));
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph("DÉTAILS DE LA RÉSERVATION").SetFontSize(12).SetBold());
                document.Add(new Paragraph($"Terrain: {reservation.Terrain?.Name}").SetFontSize(10));
                document.Add(new Paragraph($"Localisation: {reservation.Terrain?.Location}").SetFontSize(10));
                document.Add(new Paragraph($"Date: {reservation.ReservationDate:dd/MM/yyyy}").SetFontSize(10));

                var startTimeStr = $"{reservation.StartTime.Hours:D2}:{reservation.StartTime.Minutes:D2}";
                var endTimeStr = $"{reservation.EndTime.Hours:D2}:{reservation.EndTime.Minutes:D2}";
                var duration = (reservation.EndTime - reservation.StartTime).TotalHours;

                document.Add(new Paragraph($"Heure: {startTimeStr} - {endTimeStr}").SetFontSize(10));
                document.Add(new Paragraph($"Durée: {duration} heures").SetFontSize(10));
                document.Add(new Paragraph(" "));

                document.Add(new Paragraph("TARIFICATION").SetFontSize(12).SetBold());
                document.Add(new Paragraph($"Prix par heure: {reservation.Terrain?.PricePerHour:F2} د.م.").SetFontSize(10));

                var totalParagraph = new Paragraph($"TOTAL: {reservation.TotalPrice:F2} د.م.")
                    .SetFontSize(14)
                    .SetBold()
                    .SetFontColor(new DeviceRgb(0, 128, 0));
                document.Add(totalParagraph);
                document.Add(new Paragraph(" "));

                var statusColor = reservation.Status switch
                {
                    ReservationStatus.Confirmed => new DeviceRgb(0, 128, 0),
                    ReservationStatus.Pending => new DeviceRgb(255, 165, 0),
                    ReservationStatus.Cancelled => new DeviceRgb(255, 0, 0),
                    _ => new DeviceRgb(128, 128, 128)
                };
                var statusParagraph = new Paragraph($"Statut: {GetStatusText(reservation.Status)}")
                    .SetFontSize(12)
                    .SetBold()
                    .SetFontColor(statusColor);
                document.Add(statusParagraph);

                document.Add(new Paragraph(" "));
                document.Add(new Paragraph(" "));

                var footerParagraph1 = new Paragraph("Merci de votre confiance !")
                    .SetFontSize(8)
                    .SetFontColor(new DeviceRgb(128, 128, 128))
                    .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);
                document.Add(footerParagraph1);

                var footerParagraph2 = new Paragraph("Application de gestion de terrains de football")
                    .SetFontSize(8)
                    .SetFontColor(new DeviceRgb(128, 128, 128))
                    .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER);
                document.Add(footerParagraph2);

                document.Close();
                return memoryStream.ToArray();
            }
        }

        private string GetStatusText(ReservationStatus status)
        {
            return status switch
            {
                ReservationStatus.Pending => "En attente",
                ReservationStatus.Confirmed => "Confirmée",
                ReservationStatus.Cancelled => "Annulée",
                ReservationStatus.Completed => "Complétée",
                _ => "Inconnu"
            };
        }

        private string GenerateReceipt(Reservation reservation)
        {
            var startTimeStr = $"{reservation.StartTime.Hours:D2}:{reservation.StartTime.Minutes:D2}";
            var endTimeStr = $"{reservation.EndTime.Hours:D2}:{reservation.EndTime.Minutes:D2}";
            var duration = (reservation.EndTime - reservation.StartTime).TotalHours;

            return $@"
================== REÇU DE RÉSERVATION ==================
Numéro de réservation: {reservation.Id}
Date: {DateTime.Now:dd/MM/yyyy HH:mm}

CLIENT
Nom: {reservation.User?.FirstName} {reservation.User?.LastName}
Email: {reservation.User?.Email}
Téléphone: {reservation.User?.PhoneNumber}

DÉTAILS DE LA RÉSERVATION
Terrain: {reservation.Terrain?.Name}
Localisation: {reservation.Terrain?.Location}
Date: {reservation.ReservationDate:dd/MM/yyyy}
Heure de début: {startTimeStr}
Heure de fin: {endTimeStr}
Durée: {duration} heures

TARIFICATION
Prix par heure: {reservation.Terrain?.PricePerHour:F2} د.م.
Prix total: {reservation.TotalPrice:F2} د.م.

Statut: {reservation.Status}
========================================================
";
        }
    }
}
