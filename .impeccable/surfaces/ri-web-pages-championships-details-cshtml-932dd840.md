---
version: 1
slug: "ri-web-pages-championships-details-cshtml-932dd840"
primary_target: "Kajsmentkeri.Web/Pages/Championships/Details.cshtml"
related_targets: ["Kajsmentkeri.Web/Pages/Championships/List.cshtml"]
---

# Championships surfaces (list + details)

Scope: Championships List and Championship Details, the pages reached from the top menu. Users and Profile follow later in the same world. Mode: Operate.

Audience and job: one closed friend group checking on phones around match time. Enter a pick in seconds, and while doing it see every pick the visibility rule allows. Also see standings and how the money stands. Desktop is used sometimes and must offer the classic all-players table.

Constraints: the prediction visibility rule (before kick-off you only see players ranked above you) must hold in every view, including aggregates. Entering a pick must not get slower than today. All existing functions stay: join flow, high-confidence, Safe Lock, audit log, result entry, winner prediction, admin tools and modals.

## Direction contract

THESIS: every match is a TV pre-match graphic and the group is the pundit panel, each holding up their score; this replaces the spreadsheet-first grid as the default reading of the page.

OWN-WORLD: studio grey ground (#eceef2), charcoal plates (#1b1e24 / #2a2f39) with white type, broadcast red (#e4002b) for live, you and urgency, gold (#ffc400) for the leader, blue (#2364ff) for the away side. Teko for numerals and headline plates, Saira for text. Score bug with slanted edges, name plates with a rank tab, a red rule under the shell.

STORY: open the page and see your next call with the panel's visible picks under it; type two digits and your plate joins the panel; switch to Spread to see where everyone's margin lands, or Table to compare everyone across all matches.

FIRST VIEWPORT: charcoal shell with red active tab; title plate with sport bar; one ticker line (leader, your rank, money); then "Make your call": the first open match's score bug with your two boxes centred, strap with time and deadline, and the panel row of plates. Standings sit in a sticky side column on desktop and below the matches on phone.

FORM: TV sports broadcast graphics, chosen from round 2 (option 6), with the spread line from option 7 as a second view and the classic grid as a third. seed: seed:72a867bdf61a15b3

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
