<p align="center">
  <img src="RiftManager/Resources/Img/logo.png" alt="RiftManager Logo" width="112" />
</p>

<h1 align="center">RiftManager</h1>

<p align="center">
  <strong>Modern Riot Games Web Event Tracker, Unity Addressables Extractor &amp; Asset Studio for League of Legends &amp; TFT</strong><br/>
  Built with .NET 10, Avalonia UI 11, CommunityToolkit.Mvvm, AssetStudioModCLI &amp; AddressablesTools.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=flat-square&logo=dotnet" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Avalonia_UI-11.2-8B5CF6?style=flat-square&logo=avalonia" alt="Avalonia UI" />
  <img src="https://img.shields.io/badge/Riot_Games-LoL_%7C_TFT-C89B3C?style=flat-square" alt="League of Legends & TFT" />
  <img src="https://img.shields.io/badge/Version-v1.2.0.0-0EA5E9?style=flat-square" alt="Version 1.2.0.0" />
  <img src="https://img.shields.io/badge/License-MIT-10B981?style=flat-square" alt="MIT License" />
</p>

---

## Overview

**RiftManager** is a sleek, IDE-inspired desktop application for discovering, scraping, extracting, and previewing web event assets from Riot Games for **League of Legends** and **Teamfight Tactics (TFT)**.

Designed for fast datamining and asset archiving workflows, RiftManager automatically tracks active client navigation events and TFT Client Config tabs, routes each event through the right extraction pipeline (**CMS Assets**, **Nuxt Web Embeds**, or **Unity Addressables `catalog.bin` + Bundles + Audio**), and lets you inspect and preview every downloaded file directly inside its **Obsidian + Hextech Studio** workbench.

---

## Key Features

### Automatic Event Discovery & Explicit Pipeline Routing
- **League of Legends & TFT Tracking**: Fetches active client navigation events in parallel (`SemaphoreSlim`) alongside Teamfight Tactics events from Riot's Client Config API (`lol.client_settings.tft.tft_events`).
- **Explicit Event Routing (`Normal` / `EmbedWeb` / `UnityCatalog`)**: Automatically classifies events and routes them cleanly:
  - **Normal**: Downloads hero backgrounds, icons, and recursively extracted detail-page media (`.png`, `.jpg`, `.jpeg`, `.webp`, `.svg`, `.gif`, `.webm`, `.mp4`, `.ogg`, `.mp3`), stripping CDN query parameters safely.
  - **EmbedWeb**: Scrapes Nuxt SPA embeds (`embed.rgpub.io` + `assetcdn`) with 3-phase JS asset resolution, CSS `url()` parsing, inline SVG extraction, and per-event deduplication.
  - **UnityCatalog**: Discovers `catalog.bin` dynamically via HTML/CDN probing (`__NUXT__.cdnURL` > preload/script > fallback), converts binary catalogs via `BinToJson.exe`, filters bundles using full-event context keywords (`comics_*`, `play_*`, `minigame_*`), extracts Unity assets with `AssetStudioModCLI.exe`, and deep-scans extracted JSONs to download Riot audio (`AudioLocales/en_US` and `SoundFX`).
- **Hierarchical Multi-Comic Organization**: Automatically organizes multi-link events into clean per-`MetagameId` subfolders (`/Assets/<EventId>/<MetagameId>/`) with an interactive **Studio Cards** selection dialog.

### Obsidian + Hextech Studio Workbench (Avalonia UI 11)
- **Welcome Dashboard**: Live KPI overview displaying **Active Events**, **League of Legends**, **Teamfight Tactics**, and **On Disk** counts with one-click quick actions.
- **Smart Sidebar Explorer**: Instant search by title, navigation ID, or pipeline type, category filter pills (**`All`**, **`LoL`**, **`TFT`**, **`Unity`**, **`Embed`**), color-coded source/pipeline badges, and on-disk `✓` indicators.
- **Manual URL Scraper (`Scrape URL`)**: Paste any custom Riot embed, metagame, or comic URL directly into RiftManager to probe its Unity catalog or scrape its web assets on demand—even if the event is no longer listed in active navigation.
- **Downloaded Assets Browser & Live Image Preview**: Inspect every extracted file for the selected event right inside the app with search filtering, color-coded category badges (`IMG`, `SVG`, `AUD`, `VID`, `BNDL`, `DATA`), file sizes, one-click **Open** / **Reveal in Explorer**, and a live image preview canvas.
- **PakForge-Style Output Console**: Resizable, collapsible bottom console with timestamps, color-coded severity badges (`INF`, `OK`, `WRN`, `ERR`), clickable folder hyperlinks, line counter, and one-click **Copy** and **Clear**.
- **Live Progress & Cancellation**: Real-time status bar progress across catalog probing, bundle downloads, extraction, and audio scanning, with instant **Cancel** support.

### Riot Client Manifests
- **Multi-Game Manifest Downloader**: One-click download of Riot Client theme and asset manifests across **League of Legends**, **TFT**, **Arcane**, **Wild Rift**, **VALORANT**, **Legends of Runeterra**, **2XKO**, and **Riot Client** with built-in monthly cooldown protection.

---

## Project Architecture

```text
RiftManager/
├── Models/          # EventDetails, CatalogData, LogEntry, DownloadedAssetItem
├── Parsers/         # NavigationParser, DetailPageParser, WebScraper, CatalogParser
├── Services/        # EventCoordinator, EventProcessor, BundleService, EmbedAssetScraper,
│                    # RiotAudioLoader, TftEventService, AssetDownloader, ManifestService
├── Styles/          # DarkTheme.axaml (Obsidian + Hextech Studio palette)
├── Utils/           # UrlNormalizer, DirectoriesCreator, EmbeddedResourceManager, Helpers
├── Views/
│   ├── Dialogs/     # LinkSelectionDialog, ManualScrapeDialog
│   ├── ViewModels/  # MainWindowViewModel, EventItemViewModel
│   └── MainWindow   # Main Avalonia Studio window
└── Resources/       # App icon (logo.ico / logo.png), BinToJson.exe, AssetStudio
```

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows)

### Build & Run
```bash
git clone https://github.com/Neinndall/RiftManager.git
cd RiftManager/RiftManager
dotnet build -c Release
dotnet run -c Release
```

---

## Dependencies & Credits

Special thanks to the open-source projects that power **RiftManager**:

- **[Avalonia UI](https://avaloniaui.net/)** (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`) — Modern cross-platform .NET desktop UI framework.
- **[CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)** — Lightweight MVVM source generators and commands.
- **[AddressablesTools](https://github.com/nesrak1/AddressablesTools)** (`BinToJson.exe`) — Decompiles Unity Addressables `catalog.bin` files into JSON.
- **[AssetStudioModCLI](https://github.com/aelurum/AssetStudio)** — Extracts textures, JSON data, and raw assets from Unity bundles.
- **[HtmlAgilityPack](https://html-agility-pack.net/)** & **[Newtonsoft.Json](https://www.newtonsoft.com/json)** — HTML and JSON parsing for Riot publishing and embed endpoints.

---

## Disclaimer

RiftManager is an independent fan-made tool and is not affiliated with, endorsed by, or officially connected to Riot Games. League of Legends, Teamfight Tactics, and all associated assets are registered trademarks of Riot Games, Inc.

---

## License

Distributed under the MIT License. See [LICENSE](LICENSE) for more information.
