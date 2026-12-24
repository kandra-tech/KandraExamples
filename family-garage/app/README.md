# Family Garage

The history and the cost of a family's cars on the [Kandra](https://kandra.tech) engine, built from
[the brief](../prompt/PROMPT.md): first version by Google Antigravity, then reviewed and polished with Claude Code. How
it was built and what the review fixed: [BUILD-NOTES.md](../BUILD-NOTES.md).

![Dashboard](screenshots/dashboard.en.jpg)

## Build and test

Needs the .NET 10 SDK. Packages come from nuget.org and the public Kandra feed (`nuget.config`).

```bash
dotnet build FamilyGarage.slnx
dotnet test FamilyGarage.slnx
```

## Run with the demo data

```bash
dotnet run --project src/FamilyGarage.WebApi --launch-profile FamilyGarage.UI -- --ACCEPT_EULA=Y --Kandra:Setup:Mode=Demo
```

Open `https://localhost:7226` (accept the development certificate) and sign in as `admin` / `Admin!1`. The demo
installation loads two cars (one on leasing bought two years ago, one bought used last year on a bank loan) with their
monthly payments, about 25 parts and works, six providers, and about 30 refuels, services, policies and an accident with
its repair, dated relative to today. On any day it is loaded, one job is overdue, a policy ends within the look-ahead and
a payment is due.

The demo data comes in two languages with the same content and different names: English (`familygarage-demo-en`, the default) and Ukrainian (`familygarage-demo-uk`). To load the Ukrainian one add `--Kandra:Setup:DemoPackage=familygarage-demo-uk` (environment variable `Kandra__Setup__DemoPackage`).

Without `--Kandra:Setup:Mode=Demo` the first start opens the setup wizard, which creates the administrator and an empty
database. The SQLite file is in `src/FamilyGarage.WebApi/db/`; delete it to start again.

## Daily reminders

The **Upcoming reminders** data processor sends an in-app notification for every due or overdue event, once per event.
It does not run by itself until an administrator schedules it: **Admin > Scheduler > Jobs**, new job, processor
*Upcoming reminders*, a daily trigger (for example at 07:00), and the user the notifications go to as *Run as*. The
look-ahead (30 days, 1 000 km by default) is set on the job's input; the defaults come from the constants of the same
name.

## Run as a desktop app

The same application also runs in its own window (Photino, Windows first; Linux and macOS are untested):

```bash
dotnet run --project src/FamilyGarage.Desktop
```

The data (SQLite file, blobs, keys, backups) lives in `%LOCALAPPDATA%\FamilyGarage`; the first start opens the same first-run wizard. `Kandra:DataPath` overrides the folder. The window's system menu has Open data folder, Back up database and Reset to first run.

## AI assistants

The application has an MCP server at `/mcp` for AI assistants, which signs in with an API key and acts with that user's
permissions. To connect one, open **My profile**, **API keys and AI assistants**, **Connect an AI assistant**: it creates a key and
downloads a ready project folder for Claude Desktop, ChatGPT (Codex) or Antigravity (developers: also Cursor and VS Code).
The folder's README holds the steps.

## Screenshots

| | |
|---|---|
| ![Vehicle purchase on leasing](screenshots/vehicle-purchase.en.jpg) | ![Detailed service linked to an accident](screenshots/service.en.jpg) |
| ![Upcoming](screenshots/upcoming.en.jpg) | ![Financing](screenshots/financing.en.jpg) |

Ukrainian versions of every screenshot are in [screenshots/](screenshots/) (`*.uk.jpg`).
