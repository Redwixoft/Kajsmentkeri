// Synthetic demo data for the championship redesign mockups.
// Player names, picks and history are invented; replace with real data in the build.
(function () {
  const NOW = new Date('2026-05-19T19:40:00');

  const rules = { winner: 2, exact: 3, only: 2 };

  const championship = {
    name: 'IIHF World Championship', year: 2026, sport: 'hockey', host: 'Switzerland',
    entryFee: 10, lastPaysDouble: true, runnerUpFree: true,
    visibilityRules: true, highConfidence: true, rarityBonus: 1, rules,
    winnerPickLocked: true,
  };

  const playerNames = ['Paľo', 'Ďuro', 'Jano', 'Miro', 'Lubo', 'Rado', 'Ferko', 'Marek', 'Igor', 'Ťuťo'];
  const ME = 'Paľo';
  const skill = { 'Paľo': .70, 'Ďuro': .74, 'Jano': .66, 'Miro': .62, 'Lubo': .64, 'Rado': .52, 'Ferko': .58, 'Marek': .60, 'Igor': .55, 'Ťuťo': .50 };
  const winnerPicks = { 'Paľo': 'Canada', 'Ďuro': 'Sweden', 'Jano': 'Canada', 'Miro': 'Finland', 'Lubo': 'Czechia', 'Rado': 'Slovakia', 'Ferko': 'Slovakia', 'Marek': 'Switzerland', 'Igor': 'United States', 'Ťuťo': 'Slovakia' };

  // [home, away, kickoff, result or null]
  const fixtures = [
    ['Slovakia', 'Kazakhstan', '2026-05-09T16:20', '5:1'],
    ['Canada', 'Austria', '2026-05-09T20:20', '6:2'],
    ['Finland', 'Latvia', '2026-05-10T12:20', '2:3'],
    ['Sweden', 'Denmark', '2026-05-10T16:20', '4:0'],
    ['Czechia', 'Norway', '2026-05-10T20:20', '3:1'],
    ['Switzerland', 'Germany', '2026-05-11T20:20', '2:1'],
    ['United States', 'France', '2026-05-12T16:20', '5:2'],
    ['Slovakia', 'Latvia', '2026-05-12T20:20', '2:3'],
    ['Finland', 'Austria', '2026-05-13T16:20', '4:1'],
    ['Canada', 'Kazakhstan', '2026-05-14T20:20', '7:0'],
    ['Czechia', 'Sweden', '2026-05-15T20:20', '2:4'],
    ['Germany', 'Norway', '2026-05-16T16:20', '3:2'],
    ['Denmark', 'Switzerland', '2026-05-17T20:20', '1:4'],
    ['Slovakia', 'Canada', '2026-05-18T20:20', '3:2'],
    ['Sweden', 'Germany', '2026-05-19T16:20', '4:1'],
    ['Slovakia', 'Finland', '2026-05-19T20:20', null],
    ['Canada', 'Latvia', '2026-05-20T16:20', null],
    ['Czechia', 'Switzerland', '2026-05-20T20:20', null],
    ['United States', 'Denmark', '2026-05-21T16:20', null],
  ];

  // deterministic pseudo-random
  let seed = 20260519;
  const rnd = () => { seed |= 0; seed = seed + 0x6D2B79F5 | 0; let t = Math.imul(seed ^ seed >>> 15, 1 | seed); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; };
  const winScores = [[2, 1], [3, 1], [3, 2], [4, 1], [2, 0], [4, 2], [3, 0], [5, 2], [1, 0], [4, 3]];
  const parse = s => s.split(':').map(Number);
  const winnerOf = ([h, a]) => h > a ? 'H' : 'A';

  const matches = fixtures.map(([home, away, kick, result], i) => {
    const res = result ? parse(result) : null;
    const picks = {};
    playerNames.forEach(p => {
      const upcoming = !res;
      if (upcoming) {
        // not everyone has picked yet
        if (p === ME && i === 15) return;               // the match you still need to pick
        if (rnd() < (i === 15 ? .35 : .55)) return;
      }
      const favHome = res ? winnerOf(res) === 'H' : rnd() < .5;
      const right = rnd() < skill[p];
      const homeWins = right ? favHome : !favHome;
      let [w, l] = winScores[Math.floor(rnd() * winScores.length)];
      if (res && right && rnd() < .16) { w = Math.max(...res); l = Math.min(...res); }
      picks[p] = homeWins ? [w, l] : [l, w];
    });
    if (i === 14) picks['Ťuťo'] = [1, 3]; // Ťuťo backs Germany
    if (i === 7) { playerNames.forEach(p => picks[p] = [3, 2]); picks['Ferko'] = [2, 3]; } // Ferko the only one on Latvia
    if (i === 13) { playerNames.forEach(p => picks[p] = [1, 4]); picks['Paľo'] = [3, 2]; picks['Rado'] = [2, 1]; } // Slovakia upset Canada
    return { id: 'm' + (i + 1), no: i + 1, home, away, kick: new Date(kick), result: res, picks, hc: {} };
  });
  matches[9].hc['Ďuro'] = true;     // Ďuro's rocket on Canada–Kazakhstan
  matches[3].hc['Lubo'] = true;

  // scoring
  function score(m, p) {
    const pick = m.picks[p];
    if (!m.result || !pick) return null;
    const rw = winnerOf(m.result);
    const gotWinner = winnerOf(pick) === rw && pick[0] !== pick[1];
    const exact = pick[0] === m.result[0] && pick[1] === m.result[1];
    const correctCount = playerNames.filter(q => m.picks[q] && winnerOf(m.picks[q]) === rw).length;
    const only = gotWinner && correctCount === 1;
    const oneGoalMiss = gotWinner && !exact && Math.abs(pick[0] - m.result[0]) + Math.abs(pick[1] - m.result[1]) === 1;
    let pts = 0;
    if (gotWinner) pts += rules.winner;
    if (exact) pts += rules.exact;
    if (only) pts += rules.only;
    if (m.hc[p]) pts *= 2;
    const kind = !gotWinner ? 'miss' : only && exact ? 'only-exact' : only ? 'only' : exact ? 'exact' : 'winner';
    return { pts, gotWinner, exact, only, oneGoalMiss, kind };
  }

  const finished = matches.filter(m => m.result);
  const players = playerNames.map(name => {
    let points = 0, winners = 0, exact = 0, only = 0, misses = 0; const cumulative = [];
    finished.forEach(m => {
      const s = score(m, name);
      if (s) { points += s.pts; if (s.gotWinner) winners++; if (s.exact) exact++; if (s.only) only++; if (s.oneGoalMiss) misses++; }
      cumulative.push(points);
    });
    return { name, me: name === ME, points, winners, exact, only, misses, cumulative, winnerPick: winnerPicks[name],
      prevChamp: name === 'Ďuro', prevLast: name === 'Rado', hcUsed: matches.some(m => m.hc[name] && m.result) };
  });
  const order = (a, b) => b.points - a.points || b.winners - a.winners || b.misses - a.misses || b.only - a.only;
  players.sort(order);
  players.forEach((p, i) => { p.rank = i + 1; });
  // rank before the last finished match, for movement arrows
  const prevPts = p => p.cumulative[p.cumulative.length - 2];
  [...players].sort((a, b) => prevPts(b) - prevPts(a)).forEach((p, i) => { p.prevRank = i + 1; p.move = p.prevRank - p.rank; });
  const last = players.length;
  players.forEach(p => { p.isLast = p.rank === last; p.medal = ['🥇', '🥈', '🥉'][p.rank - 1] || (p.isLast ? '💩' : ''); });

  const me = players.find(p => p.me);
  const leader = players[0], trailer = players[players.length - 1];

  // visibility: before kick-off you only see players ranked above you (leader sees none)
  function canSee(m, viewer, target) {
    if (target === viewer.name) return true;
    if (m.kick <= NOW) return true;
    const t = players.find(p => p.name === target);
    return t.rank < viewer.rank;
  }

  // pick deadline for a player on a match (from match 9 onward: leader -10 min, last +5 min)
  function deadline(m, p) {
    const d = new Date(m.kick);
    if (m.no >= 9 && p.rank === 1) d.setMinutes(d.getMinutes() - 10);
    if (m.no >= 9 && p.isLast) d.setMinutes(d.getMinutes() + 5);
    return d;
  }
  const minutesTo = d => Math.round((d - NOW) / 60000);

  const fmt = {
    date: d => `${d.getDate()}.${d.getMonth() + 1}.`,
    time: d => `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`,
    day: d => ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'][d.getDay()],
    pick: p => p ? `${p[0]}:${p[1]}` : '',
    until(min) { if (min < 60) return `${min} min`; const h = Math.floor(min / 60), m = min % 60; return h >= 24 ? `${Math.floor(h / 24)} d ${h % 24} h` : `${h} h ${m} min`; },
  };
  const flag = team => `flags/${team}.png`;

  // stats for the page
  const stats = {
    nobodyRight: finished.filter(m => !playerNames.some(p => score(m, p)?.gotWinner)).length,
    everyoneRight: finished.filter(m => playerNames.every(p => score(m, p)?.gotWinner)).length,
    scored: finished.length,
    commonResult: '3:2 (3×)',
    commonPick: '3:1 (24×)',
    lucker: 'Jano', underdog: 'Igor',
    streak: { who: 'Ďuro', len: 6 },
    drought: { who: 'Ťuťo', len: 4 },
    chaotic: 'Slovakia – Canada (7 different picks)',
  };

  const championships = [
    { id: 'wc26h', name: 'IIHF World Championship', year: 2026, sport: 'hockey', status: 'live', progress: [15, 64], standings: players.slice(0, 3).map(p => p.name), myRank: me.rank, players: 10, winners: 102, luckers: 14, onlyOnes: 6 },
    { id: 'fifa26', name: 'FIFA World Cup', year: 2026, sport: 'football', status: 'upcoming', starts: '11.6.', players: 8, joined: false, standings: [], winners: 0, luckers: 0, onlyOnes: 0 },
    { id: 'oly26', name: 'Winter Olympics – Hockey', year: 2026, sport: 'hockey', status: 'ended', standings: ['Jano', 'Paľo', 'Lubo'], myRank: 2, last: 'Igor', players: 9, winners: 141, luckers: 19, onlyOnes: 9 },
    { id: 'wc25h', name: 'IIHF World Championship', year: 2025, sport: 'hockey', status: 'ended', standings: ['Ďuro', 'Miro', 'Paľo'], myRank: 3, last: 'Rado', players: 10, winners: 388, luckers: 41, onlyOnes: 17 },
    { id: 'test', name: 'Test – penalty rules', year: 2026, sport: 'football', status: 'ended', test: true, standings: ['Igor', 'Paľo'], myRank: 2, players: 3, winners: 7, luckers: 1, onlyOnes: 0 },
  ];
  const allTime = {
    results: [['3:2', 61], ['2:1', 48], ['3:1', 44]], totalResults: 412,
    luckers: [['2:1', 22], ['3:2', 19], ['3:1', 15]],
    picks: [['3:1', 'Ďuro', 402], ['2:1', 'Jano', 377], ['3:2', 'Paľo', 351]],
    titles: [['Ďuro', 2], ['Jano', 1], ['Paľo', 1]],
  };

  // What you may see of everyone else's pick on a match (before kick-off: only players ranked above you)
  function view(m, viewer = me) {
    const others = players.filter(p => p.name !== viewer.name);
    const visible = [], hidden = [], notYet = [];
    others.forEach(p => {
      const pk = m.picks[p.name];
      if (!pk) notYet.push(p);
      else if (canSee(m, viewer, p.name)) visible.push({ p, pick: pk, s: score(m, p.name) });
      else hidden.push(p);
    });
    visible.sort((a, b) => a.p.rank - b.p.rank);
    return { visible, hidden, notYet };
  }

  window.K = { view, NOW, championship, rules, players, matches, finished, me, leader, trailer, score, canSee, deadline, minutesTo, fmt, flag, stats, championships, allTime, ME };
})();
