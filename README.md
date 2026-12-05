<div align="center">
  <img src="RiftManager/Resources/Img/logo.png" alt="RiftManager logo" width="108">
</div>

# 🌀 RiftManager

[![Latest Release](https://img.shields.io/github/v/release/Neinndall/RiftManager?color=yellow&logo=github&logoColor=white&label=Release&style=flat)](https://github.com/Neinndall/RiftManager/releases)
[![Downloads](https://img.shields.io/github/downloads/Neinndall/RiftManager/total?color=blue&logo=github&logoColor=white&label=Downloads&style=flat)](https://github.com/Neinndall/RiftManager/releases)
[![License](https://img.shields.io/github/license/Neinndall/RiftManager)](LICENSE)

**RiftManager** is a modern desktop studio built with **Avalonia UI 11** and **.NET 10** for tracking, previewing, extracting, and archiving **Riot Games web event assets** for **League of Legends** and **Teamfight Tactics (TFT)**.

Designed for fast datamining and preservation workflows, RiftManager automatically discovers active client navigation events and TFT Client Config tabs, routes each event through the right extraction pipeline (**CMS Media**, **Nuxt Web Embeds**, or **Unity Addressables `catalog.bin` + Bundles + Audio**), and lets you browse and preview every extracted file directly inside its **Obsidian + Hextech Studio** workbench.

---

## 🚀 Getting Started

### Requirements

- **Windows x64**.
- **.NET 10 Desktop Runtime** (for framework-dependent builds).
- Internet connection to fetch Riot Games event navigation, CDN assets, Unity bundles, and manifests.

### Installation & First Launch

1. Download the latest build from the [Releases page](https://github.com/Neinndall/RiftManager/releases).
2. Extract the full archive and launch `RiftManager.exe`.
3. On startup, RiftManager automatically fetches active **League of Legends** and **Teamfight Tactics** events in parallel and displays live counters on the **Welcome Dashboard**.
4. Select any event from the sidebar (or paste a custom Riot URL via **Scrape URL**) and click **Download Assets** to run the appropriate extraction pipeline.

---

## 🏛️ Main Features & Workbench

### 📊 Welcome Dashboard

When no event is selected, RiftManager greets you with a live studio overview:

- **Live KPI Cards:** Displays real-time counts for **Active Events**, **League of Legends**, **Teamfight Tactics**, and **On Disk** (already archived events).
- **Quick Actions:** One-click shortcuts to refresh active events, open the **Manual URL Scraper**, or download **Riot Client Manifests**.

### 🧭 Smart Sidebar & Event Explorer

- **Instant Search:** Filter events live by title, navigation ID, or pipeline type.
- **Category Filter Pills:** Quickly narrow the list by **`All`**, **`LoL`**, **`TFT`**, **`Unity`**, or **`Embed`**.
- **Visual Badges:** Color-coded source badges (`LoL` / `TFT` / `URL`), pipeline badges (`UNITY` / `EMBED` / `NORMAL`), and a green `✓` indicator for events already present on disk.

### 📦 Explicit Extraction Pipelines

Every discovered event is explicitly classified and routed through the right extraction engine:

| Pipeline | What it extracts |
| --- | --- |
| **🖼️ Normal (CMS)** | Downloads hero backgrounds, icons, and recursively discovered detail-page media (`.png`, `.jpg`, `.jpeg`, `.webp`, `.svg`, `.gif`, `.webm`, `.mp4`, `.ogg`, `.mp3`), safely stripping CDN query strings |
| **🌐 EmbedWeb (Nuxt SPA)** | Scrapes `embed.rgpub.io` and `assetcdn` embeds using 3-phase JS asset resolution, relative CSS `url()` parsing, inline SVG extraction, and per-event deduplication |
| **🎮 UnityCatalog (Addressables)** | Discovers `catalog.bin` dynamically via HTML/CDN probing (`__NUXT__.cdnURL` → preload/script → fallback), converts it with `BinToJson.exe`, filters bundles using full-event context keywords (`comics_*`, `play_*`, `minigame_*`), extracts assets with `AssetStudioModCLI.exe`, and deep-scans extracted JSONs for Riot voice/SFX/music (`AudioLocales/en_US` and `SoundFX`) |

- **Multi-Comic Organization:** Multi-link events open an interactive **Studio Cards** selection dialog and automatically organize extracted files into clean per-`MetagameId` subfolders (`/Assets/<EventId>/<MetagameId>/`).

### 🌐 Manual URL Scraper (`Scrape URL`)

Paste any custom Riot embed, metagame, or comic URL (such as `embed.rgpub.io`) directly into RiftManager to probe its Unity catalog or scrape its web assets on demand—even if the event is no longer listed in active client navigation.

### 🖼️ Downloaded Assets Browser & Live Preview

Inspect every downloaded and extracted file directly inside the event's **Downloaded Assets** tab without leaving the app:

- **Category Badges:** Automatically tags files as **`IMG`**, **`SVG`**, **`AUD`**, **`VID`**, **`BNDL`**, or **`DATA`** alongside formatted file sizes.
- **Live Image Preview Canvas:** Click any image to preview it instantly inside the workbench.
- **Quick File Actions:** Search downloaded files, double-click to open with your system viewer, or jump straight to the file with **Reveal in Explorer**.

### 💻 Output Console & Live Progress

- **Collapsible Bottom Console:** Resizable, PakForge-style output console with discrete timestamps, color-coded severity badges (`INF`, `OK`, `WRN`, `ERR`), clickable folder hyperlinks, line counter, and one-click **Copy** and **Clear** buttons.
- **Real-Time Progress & Cancellation:** Live status-bar progress across catalog probing, bundle downloads, extraction, and audio scanning, with instant **Cancel** support.

### 📜 Riot Client Manifests

One-click download of official Riot Client theme and asset manifests across **League of Legends**, **Teamfight Tactics**, **Arcane**, **Wild Rift**, **VALORANT**, **Legends of Runeterra**, **2XKO**, and **Riot Client**, protected by a built-in monthly cooldown.

---

## 💾 Files & Output Structure

Downloaded assets are organized cleanly beside the application under `Assets/`:

| Path | Contents |
| --- | --- |
| `Assets/<EventId>/` | Hero banners, icons, and scraped CMS/Embed media |
| `Assets/<EventId>/<MetagameId>/` | Extracted Unity bundles, converted `catalog.json`, textures, JSONs, and Riot audio (`AudioLocales` / `SoundFX`) |
| `Manifests/` | Downloaded Riot Client multi-game theme & asset manifests |

---

## 🔌 Dependencies & Credits

Special thanks to the open-source projects that power **RiftManager**:

- **[Avalonia UI](https://avaloniaui.net/)** (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`) — Modern cross-platform .NET desktop UI framework.
- **[CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)** — Lightweight MVVM source generators and commands.
- **[AddressablesTools](https://github.com/nesrak1/AddressablesTools)** (`BinToJson.exe`) — Decompiles Unity Addressables `catalog.bin` files into JSON.
- **[AssetStudioModCLI](https://github.com/aelurum/AssetStudio)** — Extracts textures, JSON data, and raw assets from Unity bundles.
- **[HtmlAgilityPack](https://html-agility-pack.net/)** & **[Newtonsoft.Json](https://www.newtonsoft.com/json)** — HTML and JSON parsing for Riot publishing and embed endpoints.

---

## 🤝 Contributing

Open an issue or submit a pull request with a clear description of the problem or feature. See [CHANGELOG.md](CHANGELOG.md) for detailed release notes and version history.

## ⚠️ Disclaimer

RiftManager is an independent fan-made tool and is not affiliated with, endorsed by, or officially connected to Riot Games. League of Legends, Teamfight Tactics, and all associated assets are registered trademarks of Riot Games, Inc.

## 📄 License

RiftManager is distributed under the [MIT License](LICENSE). Bundled third-party tools retain their respective licenses.
