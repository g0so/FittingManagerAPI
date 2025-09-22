using FittingManagerAPI.Data;
using FittingManagerAPI.DTOs;
using FittingManagerAPI.Security.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FittingManagerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FittingsController : ControllerBase
    {
        private readonly FittingDbContext _context;
        private readonly ILogger<FittingsController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        // Modified constructor to include HttpClientFactory and IConfiguration
        public FittingsController(
            FittingDbContext context, 
            ILogger<FittingsController> logger, 
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpGet("{qrCode}")]
        public async Task<ActionResult<FittingDetailDto>> GetFittingByQrCode(string qrCode)
        {
            _logger.LogInformation("API: Received request for QR Code: '{QRCode}'", qrCode);
            var sanitizedQrCode = qrCode.Trim().ToUpper();

            var fitting = await _context.Fittings
                .Include(f => f.Vendor)
                .Include(f => f.Inspections)
                .FirstOrDefaultAsync(f => f.QrCode.ToUpper() == sanitizedQrCode);

            if (fitting == null)
            {
                _logger.LogWarning("API: Fitting with QR Code '{QRCode}' was NOT FOUND in the database.", sanitizedQrCode);
                return NotFound(new { message = $"Fitting with QR Code '{qrCode}' not found." });
            }

            _logger.LogInformation("API: Successfully FOUND fitting with ID: {FittingId}", fitting.FittingId);

            var fittingDto = new FittingDetailDto
            {
                QrCode = fitting.QrCode,
                VendorName = fitting.Vendor.Name,
                LotNumber = fitting.LotNumber,
                SupplyDate = fitting.SupplyDate,
                WarrantyExpiryDate = fitting.WarrantyExpiryDate,
                CurrentStatus = fitting.CurrentStatus,
                InspectionHistory = fitting.Inspections
                    .OrderByDescending(i => i.InspectionDate)
                    .Select(i => new InspectionDto
                    {
                        InspectionDate = i.InspectionDate,
                        InspectorName = i.InspectorName,
                        Result = i.Result,
                        Notes = i.Notes
                    }).ToList()
            };

            return Ok(fittingDto);
        }

        // --- NEW AND IMPROVED AI ANALYSIS ENDPOINT (USING GEMINI API) ---
        [HttpGet("analysis/{qrCode}")]
        public async Task<ActionResult<FittingAnalysisDto>> GetFittingAnalysis(string qrCode)
        {
            _logger.LogInformation("AI API: Received analysis request for QR Code: '{QRCode}'", qrCode);
            var sanitizedQrCode = qrCode.Trim().ToUpper();

            var fitting = await _context.Fittings
                .Include(f => f.Inspections)
                .FirstOrDefaultAsync(f => f.QrCode.ToUpper() == sanitizedQrCode);

            if (fitting == null)
            {
                return NotFound(new { message = $"Fitting with QR Code '{qrCode}' not found." });
            }

            // Step 1: Construct a detailed prompt for the Gemini API
            var promptBuilder = new StringBuilder();
            promptBuilder.AppendLine("Act as an expert railway track inspector. You are analyzing the data for a track fitting. Provide a concise, one-paragraph summary of its status and highlight any potential risks or necessary actions.");
            promptBuilder.AppendLine("\n--- Fitting Data ---");
            promptBuilder.AppendLine($"QR Code: {fitting.QrCode}");
            promptBuilder.AppendLine($"Lot Number: {fitting.LotNumber}");
            promptBuilder.AppendLine($"Current Status: {fitting.CurrentStatus}");
            promptBuilder.AppendLine($"Warranty Expiry Date: {fitting.WarrantyExpiryDate}");
            promptBuilder.AppendLine("\n--- Inspection History (most recent first) ---");
            foreach (var inspection in fitting.Inspections.OrderByDescending(i => i.InspectionDate))
            {
                promptBuilder.AppendLine($"- Date: {inspection.InspectionDate}, Result: {inspection.Result}, Notes: {inspection.Notes ?? "N/A"}");
            }
            promptBuilder.AppendLine("\n--- Analysis ---");

            string aiSummary;
            try
            {
                // Step 2: Call the Gemini API
                var geminiApiKey = _configuration["Gemini:ApiKey"];
                var geminiApiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash-latest:generateContent?key={geminiApiKey}";

                var client = _httpClientFactory.CreateClient();
                
                var requestBody = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = promptBuilder.ToString() } } }
                    }
                };
                
                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                
                var response = await client.PostAsync(geminiApiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("AI API: Call to Gemini API failed with status code {StatusCode}", response.StatusCode);
                    aiSummary = "Error: Could not get AI analysis at this time.";
                }
                else
                {
                    // Step 3: Parse the response from Gemini
                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonResponse);
                    aiSummary = doc.RootElement
                                   .GetProperty("candidates")[0]
                                   .GetProperty("content")
                                   .GetProperty("parts")[0]
                                   .GetProperty("text")
                                   .GetString() ?? "AI analysis format was unrecognized.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI API: An exception occurred while calling the Gemini API.");
                aiSummary = "Error: An exception occurred during AI analysis.";
            }

            var analysisDto = new FittingAnalysisDto
            {
                QrCode = fitting.QrCode,
                LotNumber = fitting.LotNumber,
                CurrentStatus = fitting.CurrentStatus,
                WarrantyExpiryDate = fitting.WarrantyExpiryDate,
                AiSummary = aiSummary.Trim(),
                LastInspectionDate = fitting.Inspections.OrderByDescending(i => i.InspectionDate).FirstOrDefault()?.InspectionDate
            };

            return Ok(analysisDto);
        }
        
        [ApiKey]
        [HttpPost("/api/inspections")]
        public async Task<IActionResult> CreateInspection([FromBody] CreateInspectionDto inspectionDto)
        {
            var sanitizedQrCode = inspectionDto.QrCode.Trim().ToUpper();
            _logger.LogInformation("API: Received request to create inspection for QR Code: '{QRCode}'", sanitizedQrCode);
            
            var fitting = await _context.Fittings.FirstOrDefaultAsync(f => f.QrCode.ToUpper() == sanitizedQrCode);

            if (fitting == null)
            {
                _logger.LogWarning("API: Cannot create inspection. Fitting with QR Code '{QRCode}' was NOT FOUND.", sanitizedQrCode);
                return NotFound(new { message = $"Fitting with QR Code '{inspectionDto.QrCode}' not found." });
            }
            
            _logger.LogInformation("API: Found fitting ID {FittingId}. Creating new inspection.", fitting.FittingId);

            var newInspection = new Data.Models.Inspection
            {
                FittingId = fitting.FittingId,
                InspectorName = inspectionDto.InspectorName,
                Result = inspectionDto.Result,
                Notes = inspectionDto.Notes,
                InspectionDate = DateTime.UtcNow
            };

            await _context.Inspections.AddAsync(newInspection);
            await _context.SaveChangesAsync();

            _logger.LogInformation("API: Successfully created new inspection.");
            return StatusCode(201, new { message = "Inspection created successfully." });
        }
    }
}

