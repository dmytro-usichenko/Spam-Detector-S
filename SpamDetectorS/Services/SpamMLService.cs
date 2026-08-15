using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.ML;
using SpamDetectorS.Models;

namespace SpamDetectorS.Services
{
    public class SpamMLService
    {
        private static MLContext _mlContext;
        private static ITransformer _model;
        private string _dataPath;

        // List of words tracked in the dataset (fields 0-47)
        private readonly string[] _targetWords = new[]
        {
            "make", "address", "all", "3d", "our", "over", "remove", "internet",
            "order", "mail", "receive", "will", "people", "report", "addresses",
            "free", "business", "email", "you", "credit", "your", "font", "000",
            "money", "hp", "hpl", "george", "650", "lab", "labs", "telnet", "857",
            "data", "415", "85", "technology", "1999", "parts", "pm", "direct",
            "cs", "meeting", "original", "project", "re", "edu", "table", "conference"
        };

        // List of characters tracked (fields 48-53)
        private readonly char[] _targetChars = new[] { ';', '(', '[', '!', '$', '#' };

        public SpamMLService(IWebHostEnvironment env)
        {
            _mlContext = new MLContext(seed: 0);
            _dataPath = Path.Combine(env.ContentRootPath, "Data", "spambase.data");

            if (File.Exists(_dataPath))
            {
                TrainModel();
            }
        }

        private void TrainModel()
        {
            // Load the data
            IDataView dataView = _mlContext.Data.LoadFromTextFile<SpamInput>(
                path: _dataPath, hasHeader: false, separatorChar: ',');

            var dataSplit = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

            // Get all SpamInput property names except Label
            var featureColumns = typeof(SpamInput).GetProperties()
                .Where(p => p.Name != nameof(SpamInput.Label))
                .Select(p => p.Name)
                .ToArray();

            // Build the pipeline
            var pipeline = _mlContext.Transforms.Concatenate("Features", featureColumns)
                .Append(_mlContext.BinaryClassification.Trainers.FastTree(labelColumnName: "Label"));

            // Train the model
            _model = pipeline.Fit(dataSplit.TrainSet);
        }

        public SpamPrediction Predict(SpamInput input)
        {
            if (_model == null) return new SpamPrediction { IsSpam = false, Probability = 0 };

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<SpamInput, SpamPrediction>(_model);
            return predictionEngine.Predict(input);
        }

        // Levenshtein distance algorithm for typo tolerance
        private int ComputeLevenshteinDistance(string s, string t)
        {
            if (string.IsNullOrEmpty(s)) return string.IsNullOrEmpty(t) ? 0 : t.Length;
            if (string.IsNullOrEmpty(t)) return s.Length;

            int[,] d = new int[s.Length + 1, t.Length + 1];

            for (int i = 0; i <= s.Length; d[i, 0] = i++) { }
            for (int j = 0; j <= t.Length; d[0, j] = j++) { }

            for (int i = 1; i <= s.Length; i++)
            {
                for (int j = 1; j <= t.Length; j++)
                {
                    int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            return d[s.Length, t.Length];
        }

        public SpamInput ProcessTextToFeatures(string text)
        {
            var input = new SpamInput();
            if (string.IsNullOrWhiteSpace(text)) return input;

            string lowerText = text.ToLower();

            // Split the text into individual words, ignoring punctuation
            var wordsInText = lowerText.Split(new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?', ';', ':', '-', '\"', '\'' }, StringSplitOptions.RemoveEmptyEntries);

            float totalWords = wordsInText.Length;
            if (totalWords == 0) totalWords = 1;

            var properties = typeof(SpamInput).GetProperties();

            // 1. Word frequency (WordFreq_...) with typo tolerance
            for (int i = 0; i < _targetWords.Length; i++)
            {
                float count = 0;
                string targetWord = _targetWords[i];

                foreach (var word in wordsInText)
                {
                    // Exact match OR (word longer than 4 chars with at most 1 typo)
                    if (word == targetWord || (targetWord.Length > 4 && ComputeLevenshteinDistance(word, targetWord) <= 1))
                    {
                        count++;
                    }
                }

                float freq = 100.0f * count / totalWords;
                properties[i].SetValue(input, freq);
            }

            // 2. Character frequency (CharFreq_...)
            int charStartIndex = 48;
            float totalChars = text.Length;
            if (totalChars == 0) totalChars = 1;

            for (int i = 0; i < _targetChars.Length; i++)
            {
                float count = text.Count(c => c == _targetChars[i]);
                float freq = 100.0f * count / totalChars;
                properties[charStartIndex + i].SetValue(input, freq);
            }

            // 3. Capital-letter run statistics (CapitalRunLength...)
            var capitalRuns = Regex.Matches(text, "[A-Z]+")
                .Select(m => m.Length)
                .ToList();

            if (capitalRuns.Any())
            {
                input.CapitalRunLengthAverage = (float)capitalRuns.Average();
                input.CapitalRunLengthLongest = capitalRuns.Max();
                input.CapitalRunLengthTotal = capitalRuns.Sum();
            }
            else
            {
                input.CapitalRunLengthAverage = 0;
                input.CapitalRunLengthLongest = 0;
                input.CapitalRunLengthTotal = 0;
            }

            return input;
        }
    }
}