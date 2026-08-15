using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpamDetectorS.Data;
using SpamDetectorS.Models;
using SpamDetectorS.Services;

namespace SpamDetectorS.Controllers
{
    public class SpamController : Controller
    {
        private readonly SpamMLService _mlService;
        private readonly SpamDbContext _context;

        // Dependency injection for the ML service and database context
        public SpamController(SpamMLService mlService, SpamDbContext context)
        {
            _mlService = mlService;
            _context = context;
        }

        // GET: Home page with the input form
        [HttpGet]
        public IActionResult Index()
        {
            return View(new EmailCheckViewModel());
        }

        // POST: Process the submitted text and save the result to the DB
        [HttpPost]
        public IActionResult Check(EmailCheckViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.RawText))
            {
                return View("Index", model);
            }

            // 1. Run the ML.NET analysis
            var features = _mlService.ProcessTextToFeatures(model.RawText);
            var prediction = _mlService.Predict(features);

            model.IsSpamResult = prediction.IsSpam;
            model.Probability = prediction.IsSpam ? prediction.Probability : (1.0f - prediction.Probability);

            // 2. Determine the risk category for the database record
            int categoryId = 1; // "Safe"
            if (prediction.IsSpam)
            {
                // 90%+ confidence -> "Definite Spam", otherwise -> "Likely Spam"
                categoryId = model.Probability > 0.90f ? 3 : 2;
            }

            // 3. Save the result to the EmailCheckRecords table
            var record = new EmailCheckRecord
            {
                RawTextSnippet = model.RawText.Length > 100 ? model.RawText.Substring(0, 100) + "..." : model.RawText,
                IsSpam = prediction.IsSpam,
                ConfidenceScore = model.Probability,
                CheckDate = DateTime.Now,
                RiskCategoryId = categoryId
            };

            _context.EmailCheckRecords.Add(record);
            _context.SaveChanges();

            return View("Index", model);
        }

        // GET: Full history of past checks
        [HttpGet]
        public IActionResult History()
        {
            try
            {
                // Use .Include() to pull in the category name from the related RiskCategory table
                var history = _context.EmailCheckRecords
                    .Include(r => r.RiskCategory)
                    .OrderByDescending(r => r.CheckDate)
                    .ToList();

                return View(history);
            }
            catch (Exception)
            {
                TempData["Error"] = "Could not load check history. Please try again.";
                return View(new List<EmailCheckRecord>());
            }
        }

        // GET: Dashboard statistics
        [HttpGet]
        public IActionResult Dashboard()
        {
            try
            {
                var data = _context.EmailCheckRecords.ToList();
                return View(data);
            }
            catch (Exception)
            {
                TempData["Error"] = "Could not load dashboard data. Please try again.";
                return View(new List<EmailCheckRecord>());
            }
        }
    }
}