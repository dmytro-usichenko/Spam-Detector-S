# Spam Detector

An ASP.NET Core MVC web app that classifies raw email text as spam or not, using a binary classification model trained with ML.NET on the UCI Spambase dataset.

## Overview

Paste in raw email text and the app extracts the same 57 statistical features used in the classic [UCI Spambase dataset](https://archive.ics.uci.edu/dataset/94/spambase) (word frequencies, character frequencies, capital-letter run lengths), runs them through a trained FastTree binary classifier, and returns a spam/not-spam prediction with a confidence score. Every check is logged to a database with a browsable history and dashboard.

## How the ML pipeline works

- **Training**: on startup, the app loads `spambase.data` (4,601 labeled emails from the UCI dataset) and trains an ML.NET `FastTree` binary classifier on the 57 numeric features.
- **Feature extraction**: incoming email text is converted into the same 57 features the model was trained on — frequency of specific target words (`free`, `money`, `credit`, etc.), frequency of specific characters (`$`, `!`, `#`, etc.), and statistics on runs of capital letters.
- **Typo tolerance**: word matching uses Levenshtein edit distance, so a word like "fr33" or a single-character typo of a target word still counts toward that word's frequency — a small but real improvement over naive exact-string matching.
- **Prediction**: the trained model scores the extracted features and returns a spam probability.

## Features

- Spam/not-spam classification of arbitrary pasted text
- Full history of past checks (email snippet, result, confidence score, risk category, timestamp)
- Dashboard view of check statistics
- Three-tier risk categorization (Safe / Likely Spam / Definite Spam) based on model confidence
- EF Core Code-First with SQLite for persistence

## Tech stack

- C# / ASP.NET Core MVC (.NET 8)
- ML.NET (FastTree binary classifier)
- Entity Framework Core (SQLite)
- Bootstrap for UI

## Project structure

```
SpamDetectorS/
├── Controllers/SpamController.cs   # Routes: check, history, dashboard
├── Services/SpamMLService.cs       # Feature extraction + ML.NET training/prediction
├── Data/
│   ├── SpamDbContext.cs            # EF Core context, seed data
│   └── spambase.data               # UCI Spambase training dataset
├── Models/                         # SpamInput (ML features), EmailCheckRecord, RiskCategory, etc.
├── Migrations/                     # EF Core Code-First migration history
└── Views/Spam/                     # Index (check form), History, Dashboard
```

## Running locally

**Requirements:** .NET 8 SDK, Visual Studio 2022+ (or `dotnet` CLI).

1. Clone the repo and open `SpamDetectorS.sln`
2. Restore packages (automatic on build)
3. Apply migrations to create the local SQLite database:
   ```
   dotnet ef database update
   ```
4. Run the project (F5, or `dotnet run`). The model trains automatically on startup using `Data/spambase.data`.

## Dataset attribution

Training data: [UCI Machine Learning Repository — Spambase](https://archive.ics.uci.edu/dataset/94/spambase), a well-known public dataset for spam classification research.

## Possible next steps

- Persist the trained model to disk (`.zip` via ML.NET's model save/load) instead of retraining on every app startup
- Add unit tests for the feature-extraction logic
- Expose a JSON API endpoint in addition to the MVC views
