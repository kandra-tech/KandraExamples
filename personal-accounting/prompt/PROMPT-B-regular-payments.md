# Personal Accounting, part B: regular payments - extension brief (v2)

The second step of Personal Accounting & Budgets. It **extends the existing `PersonalAccounting` configuration** built
from [PROMPT.md](PROMPT.md) (part A); it does not start a new project.

## First

1. Open the existing `PersonalAccounting` project. Build it, run its tests and start it once with the demo data, so you
   know the starting point is healthy.
2. Read the project's `AGENTS.md` and the skills it names for planning and for each kind of object you add. Read the
   existing catalogs, documents, registers, reports and dashboard before adding anything, and reuse them where this
   brief says so (the currency conversion service and the calendar-month helper in particular).

## What to build

Regular payments: AI subscriptions, streaming, software, internet, mobile plans, domains. Each is charged every month,
every year or every few months. The application knows each plan's terms and what is due when, prepares the payment,
and shows what the subscriptions cost and whether each plan fits its use.

A plan has a **fixed price** (which may be 0) and any number of **usage kinds**: minutes, SMS, gigabytes, tokens, extra
AI usage. For each usage kind the plan says how much is **included** and what is charged **over the limit**. Some plans
also let the user set a **budget for extra usage** on top of the fixed price.

| Example | Fixed price | Included | Over the limit | Extra usage budget |
|---|---|---|---|---|
| Home internet, streaming | the price | - | - | - |
| Mobile plan | the price | 800 minutes, 100 SMS, 20 GB | a price per minute, SMS and GB | - |
| Mobile plan with unlimited calls | the price | unlimited minutes, 50 GB | data stops at the limit, nothing is charged | - |
| AI plan with extra usage | the price | the plan's own limits, not measured | extra usage, billed in money | e.g. 30 USD a month |
| AI API account | 0 | nothing | everything, per million tokens or simply in money | optional |
| Cloud storage, free plan | 0 | 15 GB | a price per GB | - |
| Domain name | the annual price, every 12 months | - | - | - |

Extra usage is paid in one of two ways, and both must work: **with the next regular charge** (the provider bills what
went over), or **in the middle of the period** (the user buys a 5 GB package or 10 USD of AI credits).

Build exactly what is listed here. Do not change the behaviour of part A except where this brief says so.

**Out of scope:** carrying unused allowances or credits into the next period, recording usage without a payment,
billing periods shorter than a month, refunds (enter them as an Income), filling the Budget from subscriptions, and any
connection to a bank or a provider.

## How the application should be modelled

Same model as part A: catalogs hold things, documents record events and post to registers, registers are never edited by
hand, reports read registers. In particular:

- **A plan's terms are periodic information registers written by a "Set plan terms" document.** The subscription itself
  stores no price and no limit, so a change of terms keeps the old ones for the old charges.
- **"Paid until" and "next charge" are derived, never stored on the subscription.** The register of paid charges says
  which charges are covered; the schedule comes from the subscription's first charge date and billing period.
- **A subscription payment is its own document, not an Expense.** It posts to part A's account balances and category
  turnover, so every part A report, budget and dashboard figure includes it without a second entry.
- **What the provider billed always wins.** Terms and quantities only suggest an amount; the user can type another.
- Charge dates and period bounds are **calendar days, not instants**. They must not move for a user east or west of UTC.

### The charge schedule

- Charge number *k* (from 0) is the first charge date plus *k* × the billing period in months, always counted from the
  **first** charge date. A day the month does not have becomes its last day: 31 January, 28 February, 31 March.
- There are no charges after the end date.
- A charge is **covered** when a posted regular payment names it. The **next charge** is the earliest one that is not
  covered. It is **overdue** when its date is before today in the user's time zone.

### Which period the usage belongs to

- A **usage period** runs from one charge date to the day before the next one. Before the first charge date there is one
  more period of the same length, because the first tracked charge may bill earlier usage.
- A **regular payment** pays the fixed price of its charge date, and the usage of the period that **ended** the day
  before it.
- An **extra payment** belongs to the usage period that contains its date.
- The terms for a period's usage are those valid on the period's last day. If there are none yet, use those valid on the
  charge date.

## Reference data (catalogs)

- **Usage kind**: name, unit. Seed Calls (min), SMS (pcs), Mobile data (GB), Storage (GB), AI tokens (million), Extra AI
  usage (USD). A kind can be measured in money.
- **Subscription**, a hierarchical catalog with groups (AI, Entertainment, Connection, ...):
  - name;
  - expense category (part A's Category) and default account (part A's Account);
  - currency (part A's Currency): the one the provider charges in, which may differ from the account's;
  - billing period in months (a whole number from 1; 12 is annual);
  - first charge date: the first charge to track here, not the day the user signed up. For a free trial it is the first
    paid charge;
  - end date (optional): the last day a charge may fall on;
  - website and comment (optional).

  The first charge date, billing period and currency cannot change once the subscription has a posted payment. To
  change them, end the subscription and create a new one. A new price or new limits need only new terms.
- **Setting (constant):** "Prepare payments, days ahead", 3 by default.

## Documents

Both have a printable PDF form like part A's documents.

### Set plan terms

Date, subscription, fixed price, extra usage budget (optional), expected extra cost (optional), and lines, one per usage
kind. Amounts are per billing period, in the subscription's currency.

| Line field | Meaning |
|---|---|
| Usage kind | at most one line per kind |
| Included | the quantity the fixed price covers. 0 means every unit is charged; **empty means unlimited** |
| Price over the limit | empty means nothing is ever charged: usage stops or slows down at the limit |
| Per quantity | what the price buys: 1 by default (a price per 1 GB, per 1 minute) |

- The fixed price is required and may be 0. An unlimited kind cannot have a price over the limit.
- The **extra usage budget** is the most the user wants to pay above the fixed price in one period.
- The **expected extra cost** is an estimate for planning. It is never copied into a payment.
- **A document holds the complete terms.** A usage kind missing from the newest document is no longer part of the plan,
  even if an older document had it.
- A new document for a subscription that has terms starts as a copy of the current ones.

### Subscription payment

Date, subscription, kind (enumeration: **regular** / **extra**), charge date (regular only), account, fixed amount
(regular only), usage lines, amount charged, comment.

Usage lines: usage kind, used quantity (regular), bought quantity (extra), included, over the limit, amount.

**A regular payment**

- Choosing the subscription fills in the next charge date, the default account, the fixed price valid on the charge
  date, and one line per usage kind of the terms. With no terms valid on that date it says so and names the
  subscription; it does not fill in 0. The user can change all of it.
- Typing a used quantity calculates the rest: over the limit = used − included − quantity bought in the same usage
  period, not below 0; amount = over the limit × price ÷ per quantity.
- The used quantity is optional: a user who has only the bill types the amount. A typed amount is never overwritten by
  saving or posting.
- **The amount of a kind that can be charged starts empty, not 0.** A draft can be saved without it; posting is refused
  until there is a quantity or an amount. 0 is a valid answer. A kind that is never charged has the amount 0.
- A payment of 0 can be posted: it covers a period with nothing to pay.

**An extra payment**

- Records extra usage bought between two charges. It has no charge date and no fixed amount and covers no charge, and a
  period can have any number of them.
- Each line has an amount above 0 and, optionally, the quantity bought.

**The amount charged** is in the account's currency, the other amounts in the subscription's:

- same currency: always fixed amount + usage amounts, not editable;
- different currencies: suggested from the exchange rates valid on the document's date. The user can type what the bank
  actually took, and a typed amount survives saving and posting.

**The extra usage budget never blocks a payment**: the money is already spent. Going over it is shown in the reports.

## Registers and posting

New registers:

| Register | Kind | Written by | Meaning |
|---|---|---|---|
| Plan prices | periodic information, bound to its document | Set plan terms | per subscription: fixed price, extra usage budget, expected extra cost, valid from the document's date |
| Plan limits | periodic information, bound to its document | Set plan terms | per subscription and usage kind: included, price over the limit, per quantity, valid from the document's date |
| Paid charges | periodic information, bound to its document | Subscription payment (regular) | one record per subscription and charge date, also for a payment of 0; its period is the charge date, not the payment's date |
| Subscription costs | accumulation, turnovers | Subscription payment | per subscription and part (enumeration: fixed / usage): the amount in the subscription's currency and in the base currency, on the payment's date |
| Plan usage | accumulation, turnovers | Subscription payment | per subscription and usage kind: used, bought and over-limit quantity, and the amount in the subscription's currency, on the **first day of the usage period** |

Subscription payment also writes to part A's registers, exactly as an Expense does:

- **Account balances** (out): the amount charged, with the subscription's category.
- **Category turnover**: the amount charged, in the account currency and in the base currency.

Posting rules, on top of part A's:

- The base-currency amounts of the Subscription costs entries add up **exactly** to the base-currency amount written to
  Category turnover. Split that amount between the fixed and usage parts in proportion, and give the rounding difference
  to the larger part.
- A payment of 0 writes its Paid charges record and the quantities used, and no money anywhere.
- Posting is refused, with a localized message, when:
  - the charge date is not on the subscription's schedule, or is after its end date;
  - another posted regular payment already covers the same charge;
  - the subscription's category is not an expense category;
  - the fixed and usage amounts add up to 0 but the amount charged is not 0, or the other way round;
  - an exchange rate is missing.

## Preparing payments

A data processor, **Prepare subscription payments**, that can be started by hand or by the scheduler:

- For every charge that is not covered and is due within the "days ahead" setting (overdue ones included), it creates a
  **draft** regular payment dated on the charge date and filled as above. It never posts one.
- It skips a charge that already has a payment, draft or posted, so running it twice creates nothing new.
- A subscription it cannot fill, for example one without terms, is reported in the run's log, and the rest are still
  prepared.
- When it created something, it sends one in-app notification to the user it runs for, with the number of drafts and how
  many of them wait for usage.

An application cannot ship a schedule. The `README.md` says how an administrator sets up the daily run.

## Changes to part A

- **Dashboard**: two more tiles and a table.
  - "Subscriptions per month": the total monthly equivalent in the base currency (see the Subscriptions report).
  - "Overdue charges": their number; lower is better.
  - "Next charges": the charges due in the next 30 days and the overdue ones, soonest first.
- **Transaction journal** and **Account statement** show the new document's name, as they do for the other documents.
- **Navigation**: a Subscriptions folder with the catalogs, both documents, the reports and the processor, and a
  quick-add entry for Subscription payment.
- No other part A code changes. Budget vs. actual and Spending by category must include subscription payments as they are.

## Screens

Reports are tables and export to CSV, Excel and PDF, as in part A. Base-currency figures for charges that have not
happened yet use today's rates.

1. **Upcoming charges** (a report): choose the number of days ahead (30 by default). One row per charge that is not
   covered: subscription, charge date, fixed price valid on that date, expected extra cost, total in the subscription's
   currency and in the base currency, overdue flag. A total in the base currency.
2. **Subscriptions** (a report, no required parameters): the subscriptions that have not ended, by group: billing period,
   current fixed price, expected extra cost, next charge date, extra usage budget, extra usage paid so far for the
   current usage period, and the **monthly equivalent** and **annual equivalent** in the base currency. Monthly
   equivalent = (fixed price + expected extra cost) ÷ billing period in months. A subscription with a price of 0 and no
   estimate shows an empty cost, not 0, and is not counted in the totals.
3. **Plan usage** (a report): choose a period and optionally subscriptions. Per subscription, usage period and usage
   kind: included, used, bought, over the limit, % of the included quantity used, amount. Per subscription and usage
   period: the extra usage budget, the amount paid for usage and an over-budget flag. It answers whether a plan is too
   small or too big. An unknown quantity is empty, not 0.
4. **Subscription costs** (a report): choose a period; per subscription and calendar month: fixed, usage and total in the
   base currency, with totals.
5. Forms for the new catalogs and documents.

## Non-functional

As in part A: every new label, message, notification and print form in English and Ukrainian resource files. The
database change is **one new migration on top of the existing ones**: a database created by part A must upgrade and keep
its data.

## Seed data

Add to the existing demo data, in **both** the English and the Ukrainian package. Use generic service names, not real
brands, and dates relative to today, none of them after today except charges still to come.

- The usage kinds listed above, and seven subscriptions in three groups: an AI plan with an extra usage budget and an AI
  API account (both in USD), a mobile plan with minutes, SMS and GB, home internet, streaming, cloud storage on a free
  plan, and a domain name charged every 12 months.
- Terms for each of them covering the first charges, and later terms for the mobile plan that raise its price and its
  included GB.
- Posted payments for the last two months. Include one payment of 0, a mobile payment over its GB limit, an extra
  payment for a GB package, an extra AI payment that takes its period over the budget, and one paid in USD from the UAH
  card with a typed amount charged.
- One draft that waits for its usage, and one overdue charge with no payment. Both must be so on any day of the month the
  demo is loaded.
- The demo's existing Expense documents for subscriptions are **replaced** by subscription payments, so nothing is counted
  twice.

## Acceptance checks (write each as an automated test)

1. Posting a Subscription payment reduces the account balance and increases the category turnover, and Budget vs. actual
   for that month includes it.
2. A USD subscription paid from a UAH account with a typed amount charged: the account goes down by the typed amount, and
   the fixed and usage costs in the base currency add up exactly to the category turnover.
3. With 20 GB included and a price per GB over the limit: 18 GB used costs 0; 23 GB costs three times the price; 23 GB
   after buying a 5 GB package in the same period costs 0. A different amount typed from the bill stays.
4. A price per quantity (for example per 100 minutes) is applied in proportion.
5. Unlimited usage, and usage with no price over the limit, never produce an amount.
6. Posting a regular payment is refused while a kind that can be charged has neither a quantity nor an amount. With 0 it
   posts.
7. A payment of 0 covers its charge and moves the next charge date, and leaves balances and turnover unchanged.
8. An extra payment covers no charge, can be repeated in one period, and counts in that period's extra usage. Going over
   the budget does not stop it and is flagged in the Plan usage report.
9. Newer terms apply from their date: the fixed price to charges from that date on, the limits to usage periods that end
   on or after it. A usage kind left out of the newer terms is no longer filled in. Earlier periods keep the old terms.
10. The schedule: monthly from 31 January gives 28 (or 29) February and then 31 March; a 12-month period gives the same
    day next year; nothing falls after the end date.
11. Un-posting or deleting the last regular payment brings its charge back as the next one.
12. A second regular payment for the same charge, and a payment for a date not on the schedule, are refused.
13. Prepare subscription payments creates drafts only for the charges due, creates nothing on a second run, and prepares
    the others when one subscription has no terms.
14. The monthly equivalent of an annual subscription is its price divided by 12, and the dashboard tile equals the
    Subscriptions report's total.
15. Charge dates, usage periods and the overdue flag are right for a user in Kyiv and for a user in New York.
16. A database with only part A's migrations and data upgrades and keeps its balances.
17. All part A tests still pass.

## How to work

Work in stages and check each before the next: the catalogs, registers, documents (with their tests), the processor,
reports, the dashboard and the other changes to part A, navigation, one database migration, demo data. At the end run
the whole test suite, start the application and open every new form and report, and part A's dashboard, Transaction
journal and Budget vs. actual, once in a browser. Do not ask questions unless something blocks you.

## Deliver

The extended project, its `README.md` updated, and the tests. Do not write other documents. Finish with a reply of at
most fifteen lines: what was added, what part A code had to change, and any place where you had to deviate from this
brief and why.
