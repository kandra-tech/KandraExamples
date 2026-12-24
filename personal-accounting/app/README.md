# Personal Accounting & Budgets

A single-user personal accounting application on the [Kandra](https://kandra.tech) engine, built from
[the brief](../prompt/PROMPT.md): first version by Google Antigravity, then reviewed and polished with Claude Code. How
it was built and what the review fixed: [BUILD-NOTES.md](../BUILD-NOTES.md).

![Dashboard](screenshots/dashboard.en.jpg)

## Build and test

Needs the .NET 10 SDK. Packages come from nuget.org and the public Kandra feed (`nuget.config`).

```bash
dotnet build PersonalAccounting.slnx
dotnet test PersonalAccounting.slnx
```

## Run with the demo data

```bash
dotnet run --project src/PersonalAccounting.WebApi --launch-profile PersonalAccounting.UI -- --ACCEPT_EULA=Y --Kandra:Setup:Mode=Demo
```

Open `https://localhost:7225` (accept the development certificate) and sign in as `admin` / `Admin!1`. The demo
installation loads accounts in UAH and USD, a category tree, exchange rates, opening balances, this month's budget and
about thirty posted incomes, expenses and transfers dated relative to today.

The demo data comes in two languages with the same content and different names: English (`personalaccounting-demo-en`, the default) and Ukrainian (`personalaccounting-demo-uk`). To load the Ukrainian one add `--Kandra:Setup:DemoPackage=personalaccounting-demo-uk` (environment variable `Kandra__Setup__DemoPackage`).

Without `--Kandra:Setup:Mode=Demo` the first start opens the setup wizard, which creates the administrator and an empty
database. The SQLite file is in `src/PersonalAccounting.WebApi/db/`; delete it to start again.

## Run as a desktop app

The same application also runs in its own window (Photino, Windows first; Linux and macOS are untested):

```bash
dotnet run --project src/PersonalAccounting.Desktop
```

The data (SQLite file, blobs, keys, backups) lives in `%LOCALAPPDATA%\PersonalAccounting`; the first start opens the same first-run wizard. `Kandra:DataPath` overrides the folder. The window's system menu has Open data folder, Back up database and Reset to first run.

## AI assistants

The application has an MCP server at `/mcp` for AI assistants, which signs in with an API key and acts with that user's
permissions. To connect one, open **My profile**, **API keys and AI assistants**, **Connect an AI assistant**: it creates a key and
downloads a ready project folder for Claude Desktop, ChatGPT (Codex) or Antigravity (developers: also Cursor and VS Code).
The folder's README holds the steps.

## Screenshots

| | |
|---|---|
| ![Transfer between currencies](screenshots/transfer.en.jpg) | ![Budget vs. actual](screenshots/budget-vs-actual.en.jpg) |
| ![Transaction journal](screenshots/transaction-journal.en.jpg) | ![Spending by category](screenshots/spending-by-category.en.jpg) |

Ukrainian versions of every screenshot are in [screenshots/](screenshots/) (`*.uk.jpg`).
