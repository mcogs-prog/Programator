using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Programator.Engine;

public static class HtmlExporter
{
    public static void ExportToHtml(string sourceCode, string title, string outputPath, string? customFlashcardsPath = null)
    {
        string safeTitle = System.Net.WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(title) ? "Moja Gra PYC 3.0" : title);
        string jsCode = JsonSerializer.Serialize(sourceCode ?? "");

        string flashcardsText = "";
        if (!string.IsNullOrEmpty(customFlashcardsPath) && File.Exists(customFlashcardsPath))
        {
            flashcardsText = File.ReadAllText(customFlashcardsPath, Encoding.UTF8);
        }
        else
        {
            string defPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fiszki", "angielski.txt");
            if (File.Exists(defPath))
                flashcardsText = File.ReadAllText(defPath, Encoding.UTF8);
        }
        string jsFlash = JsonSerializer.Serialize(flashcardsText);

        string html = $$"""
<!DOCTYPE html>
<html lang="pl">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>{{safeTitle}} — PYC 3.0</title>
<style>
  body { margin:0; background:#020617; color:#f8fafc; font-family:Segoe UI, sans-serif; display:flex; flex-direction:column; align-items:center; justify-content:center; min-height:100vh; }
  .bar { width:800px; max-width:96vw; display:flex; justify-content:space-between; align-items:center; padding:8px 0; font-size:14px; color:#94a3b8; }
  .bar b { color:#38bdf8; }
  canvas { background:#0f172a; border:2px solid #334155; border-radius:10px; max-width:96vw; height:auto; cursor:pointer; touch-action:none; }
  .pad { margin-top:10px; display:flex; gap:8px; flex-wrap:wrap; justify-content:center; }
  .pad button { background:#1e293b; color:#f8fafc; border:1px solid #334155; border-radius:6px; padding:8px 14px; font-weight:bold; cursor:pointer; }
  .pad button:active { background:#0284c7; }
</style>
</head>
<body>
<div class="bar">
  <div><b>{{safeTitle}}</b> • PYC 3.0 (PROGRAMATOR 3.0.0 • OGŚ)</div>
  <button onclick="startGame()" style="background:#16a34a;color:#fff;border:0;border-radius:6px;padding:5px 12px;font-weight:bold;cursor:pointer;">↻ Restart</button>
</div>
<canvas id="c" width="800" height="560"></canvas>
<div class="pad">
  <button onpointerdown="keys.LEFT=true" onpointerup="keys.LEFT=false" onpointerleave="keys.LEFT=false">◀ LEWO</button>
  <button onpointerdown="keys.UP=true" onpointerup="keys.UP=false" onpointerleave="keys.UP=false">▲ GÓRA</button>
  <button onpointerdown="keys.DOWN=true" onpointerup="keys.DOWN=false" onpointerleave="keys.DOWN=false">▼ DÓŁ</button>
  <button onpointerdown="keys.RIGHT=true" onpointerup="keys.RIGHT=false" onpointerleave="keys.RIGHT=false">▶ PRAWO</button>
  <button onpointerdown="keys.SPACE=true" onpointerup="keys.SPACE=false" onpointerleave="keys.SPACE=false">␣ SPACJA</button>
</div>
<script>
const SOURCE = {{jsCode}};
const EMBEDDED_FLASH = {{jsFlash}};
const canvas = document.getElementById('c');
const ctx = canvas.getContext('2d');
const keys = {};
let mouseX = 0, mouseY = 0, clicks = [];

window.addEventListener('keydown', e => {
  const m = {ArrowLeft:'LEFT',KeyA:'LEFT',ArrowRight:'RIGHT',KeyD:'RIGHT',ArrowUp:'UP',KeyW:'UP',ArrowDown:'DOWN',KeyS:'DOWN',Space:'SPACE'}[e.code];
  if (m) { keys[m] = true; e.preventDefault(); }
});
window.addEventListener('keyup', e => {
  const m = {ArrowLeft:'LEFT',KeyA:'LEFT',ArrowRight:'RIGHT',KeyD:'RIGHT',ArrowUp:'UP',KeyW:'UP',ArrowDown:'DOWN',KeyS:'DOWN',Space:'SPACE'}[e.code];
  if (m) keys[m] = false;
});
canvas.addEventListener('pointerdown', e => {
  const r = canvas.getBoundingClientRect();
  mouseX = (e.clientX - r.left) * (canvas.width / r.width);
  mouseY = (e.clientY - r.top) * (canvas.height / r.height);
  clicks.push([mouseX, mouseY]);
});
canvas.addEventListener('pointermove', e => {
  const r = canvas.getBoundingClientRect();
  mouseX = (e.clientX - r.left) * (canvas.width / r.width);
  mouseY = (e.clientY - r.top) * (canvas.height / r.height);
});

const AudioCtx = window.AudioContext || window.webkitAudioContext;
let actx = null;
function playSnd(name) {
  try {
    if (!actx) actx = new AudioCtx();
    const k = String(name).toLowerCase().replace('.wav','');
    const seq = k.includes('sukces')||k.includes('success') ? [523,659,784] : k.includes('błąd')||k.includes('blad')||k.includes('error') ? [240,180] : k.includes('moneta')||k.includes('coin') ? [880,1175] : [600];
    let t = actx.currentTime;
    seq.forEach(f => {
      const o = actx.createOscillator(), g = actx.createGain();
      o.frequency.value = f; g.gain.value = 0.12;
      o.connect(g); g.connect(actx.destination);
      o.start(t); o.stop(t + 0.09); t += 0.09;
    });
  } catch {}
}

let state = null, rafId = 0;

function parseFlashcards() {
  const qs = [], as = [];
  (EMBEDDED_FLASH || '').split(/\r?\n/).forEach(l => {
    const t = l.trim();
    if (!t || t.startsWith('#')) return;
    const sep = t.includes(';') ? ';' : (t.includes('=') ? '=' : '\t');
    const p = t.split(sep);
    if (p.length >= 2) { qs.push(p[0].trim()); as.push(p.slice(1).join(sep).trim()); }
  });
  if (qs.length === 0) { qs.push('SŁOŃCE','KSIĄŻKA','WODA'); as.push('SUN','BOOK','WATER'); }
  return { qs, as };
}

function stripComment(l) {
  let inS = false;
  for (let i=0;i<l.length;i++) {
    if (l[i]==='"') inS=!inS;
    else if (l[i]==='#' && !inS) return l.slice(0,i);
  }
  return l;
}

function startGame() {
  cancelAnimationFrame(rafId);
  clicks = [];
  const raw = SOURCE.replace(/\r\n/g,'\n').split('\n');
  const lines = [];
  raw.forEach((r, idx) => {
    const c = stripComment(r);
    if (!c.trim()) return;
    let ind = 0;
    for (const ch of c) { if (ch===' ') ind++; else if (ch==='\t') ind+=4; else break; }
    lines.push({ num: idx+1, indent: ind, text: c.trim() });
  });

  state = { scene:'Gra', w:800, h:560, bg:'niebo', vars:{}, sprites:{}, funcs:{}, start:[], frame:[], cols:[], clicks:[], draws:[], activeCols:new Set(), flashQ:[], flashA:[] };

  function collect(arr, ref, parentInd) {
    const res = []; ref.i++;
    while (ref.i < arr.length && arr[ref.i].indent > parentInd) { res.push(arr[ref.i]); ref.i++; }
    return res;
  }

  const ref = { i: 0 };
  while (ref.i < lines.length) {
    const l = lines[ref.i], t = l.text;
    let m;
    if (m = t.match(/^(?:scena|scene)\s+([^\s(:]+)(?:\s*\(\s*(\d+)\s*,\s*(\d+)\s*\))?\s*:$/i)) {
      state.scene = m[1]; if (m[2]) state.w = +m[2]; if (m[3]) state.h = +m[3];
      for (const b of collect(lines, ref, l.indent)) parseDecl(b.text, state.vars);
      state.bg = state.vars['tło'] || state.vars['background'] || 'niebo';
    } else if (m = t.match(/^(?:duszek|sprite)\s+([^\s:]+)\s*:$/i)) {
      const sp = { name: m[1], props: {} }; state.sprites[sp.name] = sp;
      for (const b of collect(lines, ref, l.indent)) parseDecl(b.text, sp.props);
    } else if (m = t.match(/^(?:funkcja|func)\s+([^\s(:]+)\s*\(\s*\)\s*:$/i)) {
      state.funcs[m[1]] = collect(lines, ref, l.indent);
    } else if (/^start\s*:$/i.test(t)) {
      state.start.push(...collect(lines, ref, l.indent));
    } else if (/^(?:klatka|frame)\s*:$/i.test(t)) {
      state.frame.push(...collect(lines, ref, l.indent));
    } else if (m = t.match(/^(?:gdy|when)\s+(?:kliknięto|kliknieto|clicked)\s+([^\s:]+)\s*:$/i)) {
      state.clicks.push({ sprite: m[1], body: collect(lines, ref, l.indent) });
    } else if (m = t.match(/^(?:gdy|when)\s+([^\s]+)\s+(?:dotknie|touches)\s+([^\s:]+)\s*:$/i)) {
      state.cols.push({ a: m[1], b: m[2], body: collect(lines, ref, l.indent) });
    } else ref.i++;
  }

  canvas.width = state.w; canvas.height = state.h;
  execBlock(state.start, {});
  loop();
}

function parseDecl(txt, target) {
  const m = txt.match(/^([^:=\s]+)(?:\s*:\s*[^=\s]+)?\s*=\s*(.+)$/);
  if (m) target[m[1]] = evalExpr(m[2], {});
}

function getProp(sp, k, def) {
  for (const key of [k, k==='rozmiar'?'size':k, k==='szerokość'?'width':k, k==='wysokość'?'height':k, k==='obraz'?'image':k, k==='kolor'?'color':k, k==='wartość'?'value':k, k==='prędkość'?'speed':k]) {
    if (sp.props[key] !== undefined) return sp.props[key];
  }
  return def;
}

function getVar(name, loc) {
  if (name.includes('.')) {
    const [o, p] = name.split('.');
    if (o.toLowerCase() === state.scene.toLowerCase()) return state.vars[p] ?? 0;
    const sp = state.sprites[o];
    if (sp) return getProp(sp, p, 0);
    return 0;
  }
  if (loc[name] !== undefined) return loc[name];
  if (state.vars[name] !== undefined) return state.vars[name];
  const lo = name.toLowerCase(), up = name.toUpperCase();
  if (lo==='mysz_x'||lo==='mouse_x') return mouseX;
  if (lo==='mysz_y'||lo==='mouse_y') return mouseY;
  if (up==='LEWO'||up==='LEFT') return 'LEFT';
  if (up==='PRAWO'||up==='RIGHT') return 'RIGHT';
  if (up==='GÓRA'||up==='GORA'||up==='UP') return 'UP';
  if (up==='DÓŁ'||up==='DOL'||up==='DOWN') return 'DOWN';
  if (up==='SPACJA'||up==='SPACE') return 'SPACE';
  if (lo==='prawda'||lo==='true') return true;
  if (lo==='fałsz'||lo==='falsz'||lo==='false') return false;
  return 0;
}

function setVar(lhs, op, rhs, loc) {
  const cur = op==='=' ? 0 : getVar(lhs, loc);
  const nv = op==='+=' ? (typeof cur==='string'||typeof rhs==='string' ? String(cur)+String(rhs) : (+cur)+(+rhs)) : op==='-=' ? (+cur)-(+rhs) : rhs;
  if (lhs.includes('.')) {
    const [o, p] = lhs.split('.');
    if (o.toLowerCase() === state.scene.toLowerCase()) { state.vars[p] = nv; if (p==='tło'||p==='background') state.bg = String(nv); }
    else if (state.sprites[o]) state.sprites[o].props[p] = nv;
  } else loc[lhs] = nv;
}

function splitArgs(s) {
  const out = []; if (!s.trim()) return out;
  let d=0, inS=false, st=0;
  for (let i=0;i<s.length;i++) {
    if (s[i]==='"') inS=!inS;
    else if (!inS) {
      if (s[i]==='('||s[i]==='[') d++;
      else if (s[i]===')'||s[i]===']') d--;
      else if (s[i]===',' && d===0) { out.push(s.slice(st,i).trim()); st=i+1; }
    }
  }
  out.push(s.slice(st).trim());
  return out;
}

function evalExpr(expr, loc) {
  expr = expr.trim();
  if (!expr) return 0;
  if (expr.startsWith('[') && expr.endsWith(']')) {
    const inner = expr.slice(1,-1).trim();
    return inner ? splitArgs(inner).map(x => evalExpr(x, loc)) : [];
  }
  if (expr.startsWith('"') && expr.endsWith('"')) return expr.slice(1,-1);
  if (!isNaN(Number(expr))) return Number(expr);

  // Simple recursive descent via JS Function for safe expressions
  const fnMatch = expr.match(/^([^\s(]+)\s*\((.*)\)$/);
  if (fnMatch) {
    const fn = fnMatch[1].toLowerCase(), args = splitArgs(fnMatch[2]);
    if (fn==='losuj'||fn==='random') { const a=Math.round(+evalExpr(args[0],loc)), b=Math.round(+evalExpr(args[1],loc)); return Math.floor(Math.random()*(b-a+1))+a; }
    if (fn==='losuj_z'||fn==='choice') { const l=evalExpr(args[0],loc); return Array.isArray(l)&&l.length ? l[Math.floor(Math.random()*l.length)] : ''; }
    if (fn==='długość'||fn==='dlugosc'||fn==='len') { const l=evalExpr(args[0],loc); return l ? l.length : 0; }
    if (fn==='dodaj'||fn==='append') { const l=evalExpr(args[0],loc); if (Array.isArray(l)) l.push(evalExpr(args[1],loc)); return 0; }
    if (fn==='wczytaj_fiszki'||fn==='load_flashcards') { const f=parseFlashcards(); state.flashQ=f.qs; state.flashA=f.as; return f.qs.length; }
    if (fn==='fiszki_pytania'||fn==='flashcards_questions') return [...state.flashQ];
    if (fn==='fiszki_odpowiedzi'||fn==='flashcards_answers') return [...state.flashA];
    if (fn==='klawisz_wciśnięty'||fn==='key_pressed') return !!keys[String(evalExpr(args[0],loc)).toUpperCase()];
    if (fn==='tekst'||fn==='str') return String(evalExpr(args[0],loc));
    if (fn==='zagraj'||fn==='play') { playSnd(evalExpr(args[0],loc)); return 0; }
    if (fn==='rysuj_tekst'||fn==='draw_text') {
      const txt = String(evalExpr(args[0],loc)), x = +evalExpr(args[1],loc), y = +evalExpr(args[2],loc);
      let size = 22, color = '#FFFFFF';
      for (let k=3;k<args.length;k++) {
        if (/^(rozmiar|size)=/i.test(args[k])) size = +evalExpr(args[k].split('=')[1], loc);
        else if (/^(kolor|color)=/i.test(args[k])) color = String(evalExpr(args[k].split('=')[1], loc));
      }
      state.draws.push({ txt, x, y, size, color }); return 0;
    }
    if (state.funcs[fnMatch[1]]) { execBlock(state.funcs[fnMatch[1]], {}); return 0; }
  }

  const idxM = expr.match(/^([^\s\[]+)\[(.+)\]$/);
  if (idxM) { const t = getVar(idxM[1], loc), i = Math.round(+evalExpr(idxM[2], loc)); return t ? t[i] : ''; }

  for (const kw of [' lub ', ' or ']) { const p = expr.indexOf(kw); if (p>0) return !!(evalExpr(expr.slice(0,p),loc) || evalExpr(expr.slice(p+kw.length),loc)); }
  for (const kw of [' oraz ', ' and ']) { const p = expr.indexOf(kw); if (p>0) return !!(evalExpr(expr.slice(0,p),loc) && evalExpr(expr.slice(p+kw.length),loc)); }
  for (const op of ['==','!=','<=','>=','<','>']) {
    const p = expr.indexOf(op);
    if (p>0) {
      const l = evalExpr(expr.slice(0,p),loc), r = evalExpr(expr.slice(p+op.length),loc);
      return op==='=='?l==r:op==='!='?l!=r:op==='<='?l<=r:op==='>='?l>=r:op==='<'?l<r:l>r;
    }
  }
  // + / - / * / / / %
  let d=0, inS=false;
  for (let i=expr.length-1;i>=1;i--) {
    if (expr[i]==='"') inS=!inS;
    if (inS) continue;
    if (expr[i]===')'||expr[i]===']') d++; else if (expr[i]==='('||expr[i]==='[') d--;
    else if (d===0 && (expr[i]==='+'||expr[i]==='-')) {
      const l = evalExpr(expr.slice(0,i),loc), r = evalExpr(expr.slice(i+1),loc);
      return expr[i]==='+' ? (typeof l==='string'||typeof r==='string' ? String(l)+String(r) : (+l)+(+r)) : (+l)-(+r);
    }
  }
  for (let i=expr.length-1;i>=1;i--) {
    if (expr[i]==='"') inS=!inS;
    if (inS) continue;
    if (expr[i]===')'||expr[i]===']') d++; else if (expr[i]==='('||expr[i]==='[') d--;
    else if (d===0 && (expr[i]==='*'||expr[i]==='/'||expr[i]==='%')) {
      const l = +evalExpr(expr.slice(0,i),loc), r = +evalExpr(expr.slice(i+1),loc);
      return expr[i]==='*' ? l*r : expr[i]==='/' ? (r?l/r:0) : (r?l%r:0);
    }
  }
  if (expr.startsWith('-')) return -(+evalExpr(expr.slice(1), loc));
  return getVar(expr, loc);
}

function execBlock(block, loc) {
  const ref = { i: 0 };
  function col(pInd) { const r=[]; ref.i++; while(ref.i<block.length && block[ref.i].indent>pInd){r.push(block[ref.i]);ref.i++;} return r; }
  while (ref.i < block.length) {
    const l = block[ref.i], t = l.text;
    let m;
    if (/^(?:jeśli|if)\s+/i.test(t)) {
      const cond = evalExpr(t.replace(/^(?:jeśli|if)\s+/i,'').slice(0,-1), loc);
      const ifB = col(l.indent);
      let elB = null;
      if (ref.i < block.length && block[ref.i].indent === l.indent && /^(?:inaczej|else)\s*:$/i.test(block[ref.i].text)) elB = col(l.indent);
      if (cond) execBlock(ifB, loc); else if (elB) execBlock(elB, loc);
    } else if (m = t.match(/^([^\s+=]+)\s*(\+=|-=|=)\s*(.+)$/)) {
      setVar(m[1], m[2], evalExpr(m[3], loc), loc); ref.i++;
    } else {
      evalExpr(t, loc); ref.i++;
    }
  }
}

function render() {
  const bg = String(state.bg).toLowerCase();
  const g = ctx.createLinearGradient(0,0,0,canvas.height);
  if (bg.includes('niebo')) { g.addColorStop(0,'#0e7490'); g.addColorStop(1,'#1e3a8a'); ctx.fillStyle = g; }
  else if (bg.includes('kosmos')) { g.addColorStop(0,'#0f172a'); g.addColorStop(1,'#312e81'); ctx.fillStyle = g; }
  else if (bg.includes('łąka')||bg.includes('laka')) { g.addColorStop(0,'#166534'); g.addColorStop(1,'#14532d'); ctx.fillStyle = g; }
  else ctx.fillStyle = state.bg.startsWith('#') ? state.bg : '#0f172a';
  ctx.fillRect(0,0,canvas.width,canvas.height);

  for (const sp of Object.values(state.sprites)) {
    const x = +getProp(sp,'x',100), y = +getProp(sp,'y',100);
    const sz = +getProp(sp,'rozmiar',48), w = +getProp(sp,'szerokość',sz), h = +getProp(sp,'wysokość',sz);
    const img = String(getProp(sp,'obraz','gracz')).toLowerCase();
    const val = String(getProp(sp,'wartość', sp.name));
    if (img==='sciana'||img==='ściana'||img==='wall') {
      ctx.fillStyle = String(getProp(sp,'kolor','#475569'));
      ctx.fillRect(x-w/2, y-h/2, w, h);
    } else if (img==='karta'||img==='card') {
      ctx.fillStyle = String(getProp(sp,'kolor','#2563eb'));
      ctx.beginPath(); ctx.roundRect(x-w/2, y-h/2, w, h, 12); ctx.fill();
      ctx.strokeStyle = '#fff'; ctx.lineWidth = 2; ctx.stroke();
      ctx.fillStyle = '#fff'; ctx.font = 'bold 22px Segoe UI'; ctx.textAlign='center'; ctx.textBaseline='middle';
      ctx.fillText(val, x, y);
    } else if (img==='liczba'||img==='planeta') {
      ctx.fillStyle = img==='planeta' ? '#6366f1' : '#f59e0b';
      ctx.beginPath(); ctx.arc(x, y, sz/2, 0, Math.PI*2); ctx.fill();
      ctx.strokeStyle='#fff'; ctx.lineWidth=2; ctx.stroke();
      ctx.fillStyle='#fff'; ctx.font='bold 18px Segoe UI'; ctx.textAlign='center'; ctx.textBaseline='middle';
      ctx.fillText(val, x, y);
    } else {
      const em = {koszyk:'🧺',rakieta:'🚀',gwiazda:'⭐',gracz:'🤖',klucz:'🔑',skarb:'💎',meta:'🏁',duch:'👻',portal:'🌀'}[img] || '🟦';
      ctx.font = Math.round(Math.min(w,h)*0.75)+'px Segoe UI Emoji'; ctx.textAlign='center'; ctx.textBaseline='middle';
      ctx.fillText(em, x, y);
    }
  }
  ctx.textAlign='left'; ctx.textBaseline='top';
  for (const d of state.draws) {
    ctx.fillStyle = d.color; ctx.font = `bold ${d.size}px Segoe UI`;
    ctx.fillText(d.txt, d.x, d.y);
  }
}

function loop() {
  state.draws = [];
  while (clicks.length) {
    const [cx, cy] = clicks.shift();
    for (const h of state.clicks) {
      const sp = state.sprites[h.sprite];
      if (!sp) continue;
      const x=+getProp(sp,'x',0), y=+getProp(sp,'y',0), sz=+getProp(sp,'rozmiar',48), w=+getProp(sp,'szerokość',sz), hh=+getProp(sp,'wysokość',sz);
      if (cx>=x-w/2 && cx<=x+w/2 && cy>=y-hh/2 && cy<=y+hh/2) execBlock(h.body, {});
    }
  }
  execBlock(state.frame, {});
  for (const c of state.cols) {
    const a = state.sprites[c.a], b = state.sprites[c.b]; if (!a||!b) continue;
    const key = c.a+'|'+c.b;
    const aw=+getProp(a,'szerokość',+getProp(a,'rozmiar',48))*0.45, ah=+getProp(a,'wysokość',+getProp(a,'rozmiar',48))*0.45;
    const bw=+getProp(b,'szerokość',+getProp(b,'rozmiar',48))*0.45, bh=+getProp(b,'wysokość',+getProp(b,'rozmiar',48))*0.45;
    const hit = Math.abs(+getProp(a,'x',0)-+getProp(b,'x',0)) < aw+bw && Math.abs(+getProp(a,'y',0)-+getProp(b,'y',0)) < ah+bh;
    if (hit && !state.activeCols.has(key)) { state.activeCols.add(key); execBlock(c.body, {}); }
    else if (!hit) state.activeCols.delete(key);
  }
  render();
  rafId = requestAnimationFrame(loop);
}

startGame();
</script>
</body>
</html>
""";

        File.WriteAllText(outputPath, html, Encoding.UTF8);
    }
}
