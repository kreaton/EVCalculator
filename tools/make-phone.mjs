// Takes the README phone shot (images/phone.png, 390 x 700 at 2x) from the running app with headless Edge.
// Headless Edge will not make a window narrower than about 500 px, so this emulates the phone screen over
// the DevTools protocol instead. Needs Node 22 or later (built-in WebSocket); no packages.
// Start the app first:  dotnet run --project src/EVCalculator
// Then run:  node tools/make-phone.mjs [url]
import { spawn } from 'node:child_process';
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';

const url = process.argv[2] ?? 'http://localhost:5124/';
const out = join(dirname(fileURLToPath(import.meta.url)), '..', 'images', 'phone.png');
const edge = process.env.EDGE ?? 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const port = 9333;
const profile = mkdtempSync(join(tmpdir(), 'evcalculator-phone-'));
const sleep = ms => new Promise(r => setTimeout(r, ms));

const browser = spawn(edge, ['--headless=new', '--disable-gpu', '--hide-scrollbars', `--remote-debugging-port=${port}`,
    `--user-data-dir=${profile}`, 'about:blank'], { stdio: 'ignore' });

try {
    let target;
    for (let i = 0; i < 50 && !target; i++) {
        try { target = (await (await fetch(`http://127.0.0.1:${port}/json/list`)).json()).find(t => t.type === 'page'); }
        catch { await sleep(200); }
    }
    if (!target) throw new Error('Edge did not start');

    const ws = new WebSocket(target.webSocketDebuggerUrl);
    await new Promise((res, rej) => { ws.onopen = res; ws.onerror = rej; });
    let id = 0;
    const pending = new Map();
    ws.onmessage = e => { const m = JSON.parse(e.data); pending.get(m.id)?.(m); pending.delete(m.id); };
    const send = (method, params = {}) => new Promise((res, rej) => {
        pending.set(++id, m => m.error ? rej(new Error(m.error.message)) : res(m.result));
        ws.send(JSON.stringify({ id, method, params }));
    });

    await send('Emulation.setDeviceMetricsOverride', { width: 390, height: 700, deviceScaleFactor: 2, mobile: true });
    await send('Page.navigate', { url });
    // Wait until Blazor has rendered the calculator.
    for (let i = 0; i < 100; i++) {
        const r = await send('Runtime.evaluate', { expression: '!!document.querySelector(".charge-targets")', returnByValue: true });
        if (r.result.value) break;
        await sleep(200);
    }
    await sleep(500);
    const shot = await send('Page.captureScreenshot', { format: 'png' });
    writeFileSync(out, Buffer.from(shot.data, 'base64'));
    console.log(`Wrote ${out}`);
    ws.close();
} finally {
    browser.kill();
    await sleep(500);
    rmSync(profile, { recursive: true, force: true });
}
