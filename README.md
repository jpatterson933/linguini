# Linguini Activity Tracker

A simple web app to track activities for Linguini the dog, built with C# and ASP.NET Core.

## Features

- Track activities: Walks, Meals, Dog Park visits, Beach trips, Long Walks, and Runs
- View recent activity history
- Weekly and monthly activity summaries
- Clean, responsive web interface
- SQLite database for persistence

## Running Locally

```bash
dotnet run
```

Then open http://localhost:5000 in your browser.

## Deploying to Railway

1. Push this code to a GitHub repository
2. Create a new project on Railway
3. Connect your GitHub repository
4. Railway will automatically detect the Dockerfile and deploy

## API Endpoints

- `POST /activities` - Log a new activity
- `GET /activities` - Get all activities
- `GET /activities/{id}` - Get a specific activity
- `GET /summary/weekly` - Get weekly summary
- `GET /summary/monthly` - Get monthly summary
