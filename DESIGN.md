---
name: Kajšmentkeri Tipovačka
description: A friends' score-prediction league dressed as TV pre-match broadcast graphics.
colors:
  studio-grey: "#eceef2"
  charcoal-plate: "#1b1e24"
  charcoal-plate-raised: "#2a2f39"
  ink: "#1b1e24"
  on-plate: "#ffffff"
  dim: "#626a78"
  dim-on-plate: "#c9ced8"
  line: "#d3d7de"
  soft: "#f3f4f6"
  rail-grey: "#b8bec9"
  broadcast-red: "#e4002b"
  broadcast-red-deep: "#b70023"
  leader-gold: "#ffc400"
  away-blue: "#2364ff"
  home-grey: "#6b7280"
  pitch-green: "#12a150"
  link-blue: "#0b4fd6"
  you-tint: "#fff1f3"
  tint-winner: "#e2f5ea"
  tint-exact: "#dde7ff"
  tint-only: "#efe4ff"
  tint-only-exact: "#fff3c4"
  tint-miss: "#fde4e8"
  miss-ink: "#8c1226"
typography:
  display:
    fontFamily: "Teko, Arial Narrow, sans-serif"
    fontSize: "30px"
    fontWeight: 600
    lineHeight: 0.95
    letterSpacing: "0.01em"
  display-wide:
    fontFamily: "Teko, Arial Narrow, sans-serif"
    fontSize: "42px"
    fontWeight: 600
    lineHeight: 0.95
    letterSpacing: "0.01em"
  scoreline:
    fontFamily: "Teko, Arial Narrow, sans-serif"
    fontSize: "36px"
    fontWeight: 600
    lineHeight: 1
  headline:
    fontFamily: "Teko, Arial Narrow, sans-serif"
    fontSize: "24px"
    fontWeight: 600
    lineHeight: 1
  title:
    fontFamily: "Teko, Arial Narrow, sans-serif"
    fontSize: "26px"
    fontWeight: 600
    lineHeight: 1
  body:
    fontFamily: "Saira, Segoe UI, system-ui, sans-serif"
    fontSize: "15px"
    fontWeight: 400
    fontFeature: "tnum"
  meta:
    fontFamily: "Saira, Segoe UI, system-ui, sans-serif"
    fontSize: "12.5px"
    fontWeight: 600
  label:
    fontFamily: "Saira, Segoe UI, system-ui, sans-serif"
    fontSize: "13px"
    fontWeight: 800
    letterSpacing: "0.04em"
    fontVariation: "'wdth' 85"
  tag:
    fontFamily: "Saira, Segoe UI, system-ui, sans-serif"
    fontSize: "11px"
    fontWeight: 800
    letterSpacing: "0.06em"
rounded:
  tick: "2px"
  control: "3px"
  plate: "4px"
  card: "6px"
spacing:
  xxs: "4px"
  xs: "6px"
  sm: "8px"
  md: "12px"
  lg: "16px"
  xl: "22px"
components:
  button-plate:
    backgroundColor: "{colors.charcoal-plate}"
    textColor: "{colors.on-plate}"
    typography: "{typography.label}"
    rounded: "{rounded.control}"
    padding: "9px 14px"
    height: "40px"
  button-plate-hover:
    backgroundColor: "{colors.charcoal-plate-raised}"
  button-red:
    backgroundColor: "{colors.broadcast-red}"
    textColor: "{colors.on-plate}"
    typography: "{typography.label}"
    rounded: "{rounded.control}"
    padding: "9px 14px"
    height: "40px"
  button-red-hover:
    backgroundColor: "{colors.broadcast-red-deep}"
  button-gold:
    backgroundColor: "{colors.leader-gold}"
    textColor: "{colors.ink}"
    typography: "{typography.label}"
    rounded: "{rounded.control}"
    padding: "9px 14px"
    height: "40px"
  button-ghost:
    backgroundColor: "{colors.on-plate}"
    textColor: "{colors.ink}"
    typography: "{typography.label}"
    rounded: "{rounded.control}"
    padding: "9px 14px"
    height: "40px"
  button-small:
    padding: "5px 10px"
    height: "32px"
  nav-tab:
    textColor: "{colors.dim-on-plate}"
    typography: "{typography.label}"
    padding: "0 12px"
    height: "52px"
  nav-tab-active:
    backgroundColor: "{colors.broadcast-red}"
    textColor: "{colors.on-plate}"
  match-card:
    backgroundColor: "{colors.on-plate}"
    rounded: "{rounded.card}"
  score-bug:
    backgroundColor: "{colors.charcoal-plate}"
    textColor: "{colors.on-plate}"
    typography: "{typography.title}"
  score-box:
    backgroundColor: "{colors.soft}"
    textColor: "{colors.ink}"
    typography: "{typography.scoreline}"
    width: "42px"
    height: "46px"
  strap:
    backgroundColor: "{colors.charcoal-plate-raised}"
    textColor: "{colors.on-plate}"
    typography: "{typography.meta}"
    padding: "6px 12px"
  pundit-plate:
    backgroundColor: "{colors.charcoal-plate}"
    textColor: "{colors.on-plate}"
    rounded: "{rounded.plate}"
    width: "92px"
  pundit-plate-you:
    backgroundColor: "{colors.broadcast-red}"
    textColor: "{colors.on-plate}"
  pundit-plate-hidden:
    backgroundColor: "{colors.on-plate}"
    textColor: "{colors.dim}"
  tag-red:
    backgroundColor: "{colors.broadcast-red}"
    textColor: "{colors.on-plate}"
    typography: "{typography.tag}"
    rounded: "{rounded.tick}"
    padding: "1px 7px"
  tag-gold:
    backgroundColor: "{colors.leader-gold}"
    textColor: "{colors.ink}"
    typography: "{typography.tag}"
    rounded: "{rounded.tick}"
    padding: "1px 7px"
  chip:
    backgroundColor: "{colors.soft}"
    textColor: "{colors.ink}"
    rounded: "{rounded.control}"
    padding: "2px 7px"
  chip-winner:
    backgroundColor: "{colors.tint-winner}"
  chip-exact:
    backgroundColor: "{colors.tint-exact}"
  chip-only:
    backgroundColor: "{colors.tint-only}"
  chip-only-exact:
    backgroundColor: "{colors.tint-only-exact}"
  chip-miss:
    backgroundColor: "{colors.tint-miss}"
    textColor: "{colors.miss-ink}"
  standings-row:
    backgroundColor: "{colors.on-plate}"
    textColor: "{colors.ink}"
    height: "42px"
  standings-row-you:
    backgroundColor: "{colors.you-tint}"
---

# Design System: Kajšmentkeri Tipovačka

## Overview

**Creative North Star: "The Panel"**

Every match is a TV pre-match graphic and the friend group is the pundit panel, each member holding up their scoreline. The page reads like a sports broadcast lower third: charcoal plates with white condensed type sit on a cool studio-grey floor, a broadcast-red rule runs under the shell, and the numbers (scores, ranks, points) are set large in a tall condensed numeral face. The spreadsheet that used to be the whole page survives as the third view (Table), not the default.

Density is high but legible: plates are small (92 to 100px wide), padding is tight (a 12px gutter inside every card), and the information hierarchy comes from contrast between dark plates and white cards rather than from whitespace. Colour is semantic, never decorative: red means live, you, or urgent; gold means the top of the table and high confidence; blue is the away side; grey the home side. The build is laid over Bootstrap 5.1, which still supplies the grid container, collapses, popovers and modals; the world restyles the modal header into a plate and leaves Bootstrap's mechanics in place.

The world takes its cues from match-day broadcasts and not from betting apps: no odds, no neon, no gradients. The game's own emoji (rocket for high confidence, lock for Safe Lock, target for a one-goal miss, medals, crown, clown, poop, four-leaf clover) belong to the group's culture and appear as content inside plates and rows.

**Key Characteristics:**
- Charcoal plates with white type on a studio-grey ground; white cards carry context.
- Teko for every numeral and headline plate, condensed Saira for text and labels.
- Slanted broadcast edges on the title plate and the score bug, nowhere else.
- One red rule under the shell and under every plate header.
- Home side always on the left; outcome always encoded with colour plus a glyph.

## Colors

A cool, near-neutral studio palette with three loud broadcast signals (red, gold, blue) that each carry exactly one meaning.

### Primary
- **Broadcast Red** (broadcast-red): live, you, and urgency. The 4px rule under the shell, modal headers and standings header; the active nav tab; the hero sport bar; your own pundit plate, your standings position, your table column; the "closes in" deadline badge; the underline of every score input; the result marker on the spread line. Hover and pressed state uses **Broadcast Red Deep** (broadcast-red-deep), which also tints the rank tab of your plate.

### Secondary
- **Leader Gold** (leader-gold): the leader and high-stakes honour. First place in the standings, the ring around a high-confidence match card, Test and Final tags, the toggled state of a strap action, the Recalculate admin button, the draw segment of the lean bar and draw tokens on the spread line, and the focus ring on the title plate. Gold text on a plate (closing-soon time, saved confirmation) reads as "attention, not alarm".

### Tertiary
- **Away Blue** (away-blue): the away side, only. Away-pick stripes under plates, away tokens and the right-hand label on the spread line, the away segment of the lean bar. It doubles as the keyboard focus outline (2px, offset 2px).
- **Home Grey** (home-grey): the home side's counterpart to Away Blue: home-pick stripes, home tokens, the home lean segment. It lives as a literal in the stylesheet, not a custom property.
- **Pitch Green** (pitch-green): positive tips and saved state (the "nobody backs X" tip line, the saved in-table score box).

### Neutral
- **Studio Grey** (studio-grey): the page floor behind every card.
- **Charcoal Plate** (charcoal-plate) and **Ink** (ink): the same near-black serves as plate fill and as body text on white. **Charcoal Plate Raised** (charcoal-plate-raised) is the second plate tier: straps under the score bug, rank tabs, the shell's mobile divider.
- **On Plate** (on-plate): white type on plates and the fill of cards, boxes and ghost buttons.
- **Dim** (dim): secondary text on white (meta lines, ticker, sort labels). **Dim On Plate** (dim-on-plate): secondary text and inactive nav on charcoal.
- **Line** (line): 1px dividers between rows and the inset outline of ghost buttons and hidden plates. **Soft** (soft): wells (score inputs, standings position cells, people pills, table result column). **Rail Grey** (rail-grey): the dashed-feeling outline of "still thinking" plates and the thin scrollbars.
- **Link Blue** (link-blue): inline text links on white.

### Outcome tints
Five pale tints mark the outcome of a finished pick in chips and table cells: **Winner** (tint-winner), **Exact** (tint-exact), **Only One Right** (tint-only), **Only + Exact** (tint-only-exact, also the focus and saving fill of score inputs), **No Points** (tint-miss with miss-ink text). **You Tint** (you-tint) is the pale red behind your own standings row.

### Named Rules
**The One Meaning Rule.** Red is live, you, or urgent; gold is the leader or high confidence; blue is away. A signal colour never appears as decoration.

**The Colour-Plus-Glyph Rule.** An outcome is never colour alone. Winner pairs with a check, Exact with a bullseye, Only One Right (and Only + Exact) with a star, No Points with an x, all from Bootstrap Icons, and the point count is printed beside it.

## Typography

**Display Font:** Teko 500/600 (with Arial Narrow, sans-serif)
**Body Font:** Saira, variable width 75 to 100 and weight 400 to 800 (with Segoe UI, system-ui, sans-serif)

**Character:** Teko is the scoreboard: tall, condensed, uppercase, set tight (line-height 0.9 to 1) for numerals and plate headings. Saira is the commentator's caption: compressed with font-stretch 80 to 85% and heavy weights for labels, normal width for reading text. Body text uses tabular numerals throughout so columns of points align.

### Hierarchy
- **Display** (Teko 600, 30px, rising to 42px at 1000px and wider, line-height 0.95, uppercase): the championship title on the hero plate only.
- **Scoreline** (Teko 600, 34 to 36px, line-height 1): score inputs and results in the bug, the pick on each pundit plate.
- **Title** (Teko 600, 26px, uppercase): team names in the score bug; standings points (26px) and position (22px).
- **Headline** (Teko 600, 24px, uppercase, red 6x20px bar before it): section headings ("Make your call", "Full time", "Every pick"); also modal titles. Smaller plate headings use 19 to 22px.
- **Body** (Saira 400, 15px, tabular numerals): running text, forms, facts.
- **Meta** (Saira 600, 12 to 13.5px): strap text, ticker, panel counts, row subtitles; dim colour on white, dim-on-plate on charcoal.
- **Label** (Saira 800, 12 to 13px, font-stretch 85%, letter-spacing 0.04em, uppercase): buttons, nav tabs, view switch, filters.
- **Tag** (Saira 800, 10.5 to 11px, letter-spacing 0.06em, uppercase): status tags (Test, Ended, Final, Bronze, Live), rank tabs on plates, spread tokens.

### Named Rules
**The Scoreboard Rule.** Every number a player compares (score, rank, points, year) is set in Teko 600. Teko is never used for sentences.

**The Caption Rule.** Uppercase belongs to Teko headings and to Saira labels at 800 weight with positive tracking; reading text stays in sentence case.

## Layout

A single centred column capped at 1240px with 12px side padding (Bootstrap container). The shell is a full-width charcoal bar, 52px tall, with the brand left and nav right; under 640px the nav drops to its own full-width, horizontally scrollable row of 44px tabs.

On Details, the call column and a side column form a grid: one column on phones (matches, then standings and side boxes, then full-time results); from 1000px a `1fr / 360px` split with a 22px gap, the side column sticky at 10px from the top. The List page uses the same idea with a 340px side column. Cards stack with 12px between them; section headings take 22px above and 8px below. Internal rhythm runs on 4, 6, 8, 12, 16 and 22px.

Plate rows scroll horizontally with proximity snap rather than wrapping, so the panel stays one broadcast strip at any width. Table view keeps its header row and player column sticky inside a scroll region capped at the viewport height.

Under 560px team names in the bug and in table rows swap to three-letter codes, and section-heading meta wraps beneath the heading.

### Named Rules
**The Home-Left Rule.** The home side is always on the left and the away side on the right: in the score bug, the lean bar, the spread line axis (home wins grow leftward from the centre) and table match names.

**The Three Views Rule.** Panel, Spread and Table are three readings of the same matches, switched in place by a segmented control and remembered per browser. A new match surface provides all three or states which it omits.

## Elevation & Depth

Depth is mostly tonal: dark plates on white cards on a grey floor. Shadow appears in exactly one ambient form, under match cards; everything else that looks raised is a ring (`box-shadow: 0 0 0 2px`) used as a state marker, or an inset 1.5px outline used in place of a border.

### Shadow Vocabulary
- **Card lift** (`box-shadow: 0 1px 0 rgba(27,30,36,.08), 0 12px 24px -20px rgba(27,30,36,.5)`): match cards only.
- **Gold ring** (`box-shadow: 0 0 0 2px #ffc400`): a high-confidence match card, a spread token that hit, the flash of a plate joining the panel.
- **Inset outline** (`box-shadow: inset 0 0 0 1.5px #d3d7de`): ghost buttons, the view switch, hidden plates; darkens to ink on ghost hover.

### Named Rules
**The Ring Means State Rule.** A 2px ring is how the world says "this one is special" (high confidence, a hit, your chip); it is never used for decoration or hover.

## Shapes

Small, firm radii keyed to size: 2px on tags, tokens and flags, 3px on buttons and chips, 4px on pundit plates, 6px on cards, boxes and modals. Cards clip their content (`overflow: hidden`) so plate headers and straps run edge to edge.

The broadcast signature is the slant. The hero title plate ends in a 14px backward slant on its right edge, and the white centre of the score bug is a trapezoid widened by 10px at the bottom on each side. A 4px red rule underlines the shell, the standings header and modal headers; a 6x20px red bar precedes section headings. Score inputs are open boxes with a 3px red underline and no other border.

**The Slant Rule.** Slants belong to the title plate and the score bug centre. Other containers stay rectangular so the two slanted shapes keep reading as broadcast graphics.

## Components

### Buttons
Compact, condensed and uppercase, like on-screen action labels.
- **Shape:** gently squared (3px), minimum height 40px (32px small).
- **Plate (default):** charcoal fill, white label; hover lifts to the raised charcoal.
- **Red:** the primary call to action (Join, End championship); hover deepens.
- **Gold:** rare, for honour-level admin actions (Recalculate).
- **Ghost:** white fill with a 1.5px inset line outline; hover darkens the outline to ink.
- **Disabled:** 50% opacity, not-allowed cursor. Icons sit 6px before the label.

### Navigation
Charcoal shell with condensed 13px uppercase tabs in dim-on-plate; hover goes white; the current page is a solid red tab running the full bar height. A 4px red rule closes the shell.

### Title Plate (signature)
A red square sport bar followed by a charcoal plate with the championship name in Display and a meta line beneath; the plate's right edge is slanted. Under it, one ticker line of Meta text (leader, your rank, the money) with bold ink highlights.

### Match Card (signature)
A white card holding, top to bottom: the **score bug** (charcoal, home team left, away right, flags beside the names, a white trapezoid centre with two score boxes or the result); the **strap** (raised charcoal, kick-off time left, deadline or Live badge and icon actions right; gold text for saved and closing-soon states); then the current view: the **panel of plates**, the **spread line**, or **full-time chips**.

### Pundit Plate (signature)
A 92px (100px from 1000px) charcoal tile: a rank tab on top (rank left, earned emoji badges right), the pick in Scoreline type, the name, and a 4px stripe coloured by the backed side (home grey, away blue, draw gold). Variants: **you** (red, deep-red tab, "YOU" in the tab), **hidden** (white with line outline and a lock icon), **still thinking** (transparent with rail-grey outline and an ellipsis). When your pick saves, your plate briefly lifts with a gold ring (450ms).

### Lean Bar and Spread Line
The lean bar is a 10px track split home grey, draw gold, away blue, flanked by team code and count. The spread line places each visible pick as a small token in margin-of-victory buckets (4+ to 1 for home on the left, optional draw column, 1 to 4+ for away on the right) above an ink baseline, with a red triangle marking the result.

### Chips
Full-time picks as small soft pills: name, emoji, the pick in Teko 17px, an outcome glyph and the points. Outcome tints per the Colour-Plus-Glyph Rule; your chip carries a 2px inset ink ring.

### Cards / Containers
- **Corner Style:** 6px.
- **Background:** white on studio grey.
- **Shadow Strategy:** match cards get the card lift; standings, side boxes, list rows and the table are flat.
- **Headers:** standings and modals use a charcoal header with Teko title and a 4px red rule; side boxes use a white header with a 1px line.
- **Internal Padding:** 8 to 12px vertical, 12px horizontal.

### Standings
Rows at least 42px: a 40px soft position cell in Teko, the name with emoji honours and a dim meta line, points right-aligned in Teko. First place fills the position cell gold; your row is tinted pale red with a red position cell.

### Inputs / Fields
- **Score boxes:** soft fill, no border except a 3px red underline (2px in table cells), centred Teko numerals. Focus and saving turn the fill pale gold; saved turns it pale green with a green underline; error turns it pale red with a red inset outline.
- **Other fields:** Bootstrap form controls inside the world, unrestyled.
- **Focus (global):** 2px away-blue outline, offset 2px.

### View Switch, Filters and Sort
Segmented controls: white with an inset line outline, condensed uppercase labels in dim; the selected segment is a charcoal fill with white text (`aria-pressed` / `aria-current`).

### Tags
Tiny uppercase status tags (2px radius): red for Ended and Live, gold for Test and Final, charcoal for locked states, an outlined variant for Bronze.

## Do's and Don'ts

### Do:
- **Do** set every compared number (score, rank, points) in Teko 600 with tabular alignment.
- **Do** keep the home side on the left in every match rendering.
- **Do** pair each outcome tint with its Bootstrap Icons glyph (check, bullseye, star, x) and the points.
- **Do** use Bootstrap Icons for UI glyphs (actions, locks, carets, info) with `aria-hidden` when a label is present.
- **Do** keep the game's emoji (🚀 🔐 🎯 medals 👑 🤡 💩 🍀) as content inside plates, rows and chips.
- **Do** close plate headers (shell, standings, modals) with the 4px broadcast-red rule.
- **Do** honour the visibility rule visually: hidden picks render as white locked plates, never as blanks.

### Don't:
- **Don't** use red, gold or blue for anything other than their one meaning (live/you/urgent, leader/high confidence, away).
- **Don't** encode an outcome or a side with colour alone.
- **Don't** slant anything other than the title plate and the score bug centre.
- **Don't** add shadows beyond the single card lift; mark state with a 2px ring instead.
- **Don't** set sentences in Teko or in uppercase.
- **Don't** extend the legacy Bootstrap-era rules left in site.css (prediction cells, match rocket buttons, predictions table); they predate this world.
