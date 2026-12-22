# EV Calculator

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/EVCalculator?style=flat&logo=github&color=yellow)](https://github.com/kreaton/EVCalculator/stargazers)

⭐ If EV Calculator helps you plan your driving and charging, [star it on GitHub](https://github.com/kreaton/EVCalculator). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![EV Calculator: current battery level, charger and capacity, with the time to charge to 80 % and 100 %](images/banner.png)

**Key in your battery level and see how long it takes to charge to 80 % and 100 %. Log a trip to work out how far you drove, how much energy it took and your km/kWh.**

▶️ **Try it:** <https://kreaton.github.io/EVCalculator/>

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend, and it contacts no outside services. What you type is saved in the browser, so your battery size, charger and last readings are there next time.

## What's in it

<img src="images/phone.png" alt="EV Calculator on a phone: battery level, charger and capacity, with both charging times on one screen" width="260" align="right" />

- **Charge now** (top of the page): your current battery level, charger power in kW and usable battery capacity in kWh.
- **Recharge estimate**: charging time and energy needed to reach 80 % and 100 % from the current level.
- **Trip efficiency** (further down): odometer and battery level at the start and end of a trip, giving distance driven, energy used, average efficiency in km/kWh and a bar for the battery used. The end-of-trip level is the same value as the current battery level.
- Everything updates as you type, with warnings for readings that don't add up (odometer going backwards, battery level rising, zero capacity or charger power).
- **Reset** puts back the example values.
- Works on phone, tablet and PC, and can be added to the home screen. On a phone the charging inputs and both charging times fit on one screen.

### How it calculates

- Distance = end odometer − start odometer
- Energy used (kWh) = capacity × (start % − end %) ÷ 100
- Efficiency (km/kWh) = distance ÷ energy used
- Energy to a target (kWh) = capacity × max(0, target % − end %) ÷ 100
- Charging time (hours) = energy to the target ÷ charger power (kW)

Battery levels are clamped to 0–100 %.

## Caveats

- Battery level is taken to be proportional to usable capacity, and the charger to deliver constant power. Real charging takes longer because of charging losses, temperature, the car's own power limit and the charging curve, which slows down a lot above about 80 %.
- Use the usable (net) capacity of the battery if you know it; the gross figure overstates the energy.

## Project layout

```
EVCalculator.slnx
src/EVCalculator/
  Models/            TripInputs (what you type) and TripCalculator (the arithmetic; plain C#, no Blazor)
  Services/          InputStore: keeps the inputs in localStorage
  Pages/Home.razor   The calculator page
  Layout/            Page frame and footer
  BuildInfo.cs       Version, build time and commit shown in the footer
  wwwroot/
    index.html       Host page, <base href>
    css/app.css      All styling
    fonts/           DM Sans and Manrope (WOFF2) with their OFL licences
    manifest.webmanifest
    icons/           App icons and favicon, rendered from art/icon.svg
tests/EVCalculator.Tests/
  Program.cs         Checks the calculations without a browser
art/icon.svg         Source of the app icon
tools/
  make-icons.ps1     Renders the PNG icons from art/icon.svg
  make-banner.ps1    Takes the README banner (images/banner.png) from the running app
  make-phone.mjs     Takes the README phone shot (images/phone.png) from the running app
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/EVCalculator
```

Then open http://localhost:5124.

Stop the app before building it again. A running dev server keeps the list of files it started with, and after a rebuild the page can hang while loading.

## Tests

```bash
dotnet run --project tests/EVCalculator.Tests
```

The test runner checks distance, energy, efficiency, charging energy and time, the validation rules, clamping of battery levels, handling of non-numeric values and the duration text. The exit code is the number of failed checks.

## Publishing

Pushing to `main` runs the tests, builds the app and deploys it to GitHub Pages (<https://kreaton.github.io/EVCalculator/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

Pages serves the app from `/EVCalculator/`, so the workflow rewrites `<base href="/" />` in `index.html` to match.

## Icons and screenshots

They are made with headless Edge. The phone shot uses Node (22 or later, no packages), because headless Edge will not open a window as narrow as a phone:

```bash
powershell -File tools/make-icons.ps1
powershell -File tools/make-banner.ps1   # with the app running on localhost:5124
node tools/make-phone.mjs                # with the app running on localhost:5124
```

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/EVCalculator/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

EVCalculator is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by any car maker, charging network, Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and online service the project uses, with version, licence, source and whether it was modified. It also records where the icons and images came from and how they are licensed.
<!-- notices:end -->
