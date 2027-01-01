# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Users

One closed friend group of roughly 5–15 people who all know each other. Strangers never sign up. They mostly check the app on their phones around match time: entering a prediction before kick-off, checking who got what after the result, and watching the leaderboard move. Some members are admins: they set up championships and fix mistakes, and admin edits to predictions are audit-logged.

## Product Purpose

Kajšmentkeri Tipovačka is the group's private tipping game for major ice hockey and football tournaments (World Championships, Euros, World Cup). Everyone predicts the exact score of every match, earns points by fixed championship rules, and at the end everyone pays the entry fee to the winner. Success means the group keeps playing tournament after tournament and the banter around the results stays fun. Correct, trusted scoring matters more than anything else because real money changes hands.

## Positioning

It is built around this one group's own rules and running jokes, which a generic tipping site can't copy:
- **Money:** the winner collects the entry fee from everyone; optionally the last place pays double and the runner-up pays nothing.
- **Visibility and deadlines depend on rank:** the leader sees fewer of the others' predictions and must submit 10 minutes early, while the last-placed player sees everyone's and may submit up to 5 minutes after kick-off (from match 9 onward).
- **Bonuses:**
  - points for being the only one to pick the correct winner
  - rarity points used as a tiebreaker
  - one high-confidence 🚀 pick that doubles its points
  - Safe Lock, which copies a tracked player's picks for the final matches
- **History across tournaments:** the previous champion gets 👑, the previous last place gets 🤡, and there are all-time stats.

## Operating Context

- **Rhythm:** play follows the real tournament calendar. Predictions cluster before match start, and checking clusters right after results.
- **Results:** an admin enters them, which rescores every prediction for that match. Every change to a prediction or result goes into an audit log that players can open per match, so the history can be checked if someone disputes it.
- **Tournament setup:** an admin creates each championship by importing an Excel file.
- **Time:** all times are shown in Bratislava time.
- **End of a championship:** the winner enters an IBAN so the others can pay them.
- **Side activities on the same accounts:**
  - yearly percentage predictions (Slovak questions about sport, politics and markets, kept in app config)
  - a Secret Santa invitation page

## Capabilities and Constraints

- **Stack:** ASP.NET Core Razor Pages with Bootstrap 5.1 and server-rendered pages, plus small inline JS for AJAX prediction saves and Chart.js for the points-over-time chart.
- **Data:** PostgreSQL (Neon) through two DbContexts. The app runs migrations on startup, so running it locally touches the configured database.
- **Language:** the core game screens are in English. The percentage-prediction pages and their questions are in Slovak. This mix stays as is; no translation is planned.
- **Championship settings:** the sport type (ice hockey or football) changes the rules, since ice hockey has no draws. Scoring values and feature switches are set per championship.
- **Tests:** there is no automated test suite.

## Brand Commitments

- **Name:** "Kajšmentkeri Tipovačka", with the existing logo (`Kajsmentkeri.Web/wwwroot/kajsmetkeri-logo.png`).
- **Voice:** the roast voice is part of the product. Trash talk, mock badges (💩 for last place, 🤡 for the previous loser), and teasing in validation messages and stats are wanted. Keep it a notch milder than the current copy: playful jabs rather than outright insults. Strong swearing should be the rare punchline, not the default in every error message.
- **Emoji:** used throughout as part of the group's shared language (medals, 🚀, 🔐, 🎯, 🍀).

## Evidence on Hand

- **Real data:** championships, predictions and results in the production database (the repository dates from May 2025), used by the leaderboards, all-time stats and the user history pages.
- **Flags:** team flag images in `Kajsmentkeri.Web/wwwroot/images/flags/` (79 teams).
- **Missing:** there are no testimonials, external users or public-facing marketing, and none should be invented.

## Product Principles

1. **Scoring must be trustworthy.** Money is at stake, so rules, points and any edits must be visible and auditable to every player.
2. **Fast on a phone at match time.** Entering or checking a prediction should take seconds, one-handed, right before kick-off.
3. **Rivalry is the feature.** Rank-based twists, badges and stats exist to fuel banter between friends, so keep them prominent rather than hiding them.
4. **The house rules come first.** Future work follows this group's own rules, not tipping-site conventions.
5. **Admin work stays rare and safe.** Setup and corrections are infrequent but high-stakes, so they need confirmations and an audit trail more than speed.
