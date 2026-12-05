RiftManager - Patch Notes | v1.2.0.0

MAJOR UPDATE
This major release completely rebuilds RiftManager on Avalonia UI 11 and .NET 10 with a modern Obsidian + Hextech Studio interface (aligned with PakForge) and overhauls event scraping and routing from head to toe. Audited against the Hall of Legends 2026 logs and real Nuxt embed HTML, it introduces a Welcome Dashboard, smart sidebar search and category filters, Manual URL Scraping, an integrated Downloaded Assets Browser with live image preview, a PakForge-style collapsible Output Console, live download progress with cancellation support, discovery-based CDN and catalog detection, strict EmbedWeb asset filtering, and explicit per-type routing (`Normal` / `EmbedWeb` / `UnityCatalog`).

New Features
  - UI / Avalonia UI 11 & Obsidian Studio Redesign: Migrated the desktop interface from WPF to Avalonia UI 11.2.5 (with Inter typography and CommunityToolkit.Mvvm), introducing a sleek dark Obsidian + Hextech Gold/Cyan workbench with an IDE menu bar (`File`, `Events`, `Tools`, `View`), resizable sidebar, rounded Hero Card with tabbed event inspector, and live status bar.
  - Dashboard / Welcome Overview: Added a home dashboard displaying live KPI counters (Active Events, League of Legends, Teamfight Tactics, and On Disk) alongside one-click quick actions.
  - Sidebar / Search & Category Filter Pills: Added instant search across event titles, navigation IDs, and pipeline types, filter pills (`All`, `LoL`, `TFT`, `Unity`, `Embed`), color-coded source and pipeline badges, and green on-disk indicators for already-downloaded events.
  - Tools / Manual URL Scraper: Added a `Scrape URL` toolbar action and modal dialog to paste any custom Riot embed, metagame, or comic URL (e.g. `embed.rgpub.io`) and run it directly through the catalog/embed scraping pipeline.
  - Explorer / Downloaded Assets Browser & Live Image Preview: Added a dedicated `Downloaded Assets` tab inside every event showing all extracted local files with search filtering, category badges (`IMG`, `SVG`, `AUD`, `VID`, `BNDL`, `DATA`), file sizes, double-click launch, Reveal in Explorer, and a live image preview canvas.
  - Console / PakForge-Style Output Console: Replaced the legacy RichTextBox log with a resizable, collapsible bottom console featuring discrete timestamps, color-coded severity badges (`INF`, `OK`, `WRN`, `ERR`), clickable folder hyperlinks, line counter, and one-click Copy and Clear actions.
  - Pipeline / Live Download Progress & Cancellation: Added real-time status-bar progress reporting across catalog probing, bundle downloads, extraction, audio scanning, and embed scraping, with a Cancel button powered by `CancellationToken`.
  - Inspector / Interactive Event Links & Hero Actions: Added one-click Copy ID, Copy URL, Open in Browser, and Open Folder actions directly inside the redesigned Hero Card and Overview tab, backed by async cached hero banner loading.
  - Core / URL Normalizer & Explicit Event Routing: Added `UrlNormalizer` (`{locale}/{bcplocale}` -> `en-us`, double-slash collapsing) and explicit `EventType` routing (`Normal` / `EmbedWeb` / `UnityCatalog`) via `RefreshType()`.

Improvements
  - Architecture / Clean MVVM Reorganization: Organized the codebase into dedicated `Models/`, `Parsers/`, `Services/`, `Views/` (`Dialogs/` & `ViewModels/`), `Styles/`, and `Utils/` folders, decoupling business logic cleanly from the UI.
  - Dialogs / Redesigned Link Selection Dialog: Rebuilt `LinkSelectionDialog` in Avalonia with Obsidian Studio Cards, `MetagameId` badges, and responsive layout for multi-comic events.
  - Scraper / Discovery-Based WebScraper & Stricter EmbedAssetScraper: Discover CDN base URLs via `__NUXT__.cdnURL` > preload/script > legacy woff2, detect `catalog.bin` directly from HTML before title guessing, upgrade JS parsing to 3 phases with strict relative filtering, parse CSS `url()` safely, and deduplicate assets per event.
  - Parsers / Expanded Media & Catalog Filtering: Expanded `DetailPageParser` media support (`.webp`, `.jpeg`, `.gif`, `.webm`, `.mp4`, `.ogg`, `.mp3`), parallelized detail fetching (`SemaphoreSlim 6`) with lazy catalog probing, and generalized `CatalogParser` filters to `comics_*`, `play_*`, and `minigame_*`.
  - Services / Shared HttpClient, Audio Discovery & Unified Downloader: Switched `BundleService` to the shared injected `HttpClient` with empty-bin validation, added recursive directory fallback in `RiotAudioLoader`, and unified download logic into `AssetDownloader.DownloadFileCoreAsync`.
  - Runtime & Branding / .NET 10, New Icon & Documentation: Migrated to `.NET 10`, redesigned the application icon (`Resources/Img/logo.png` and multi-resolution `logo.ico`), and overhauled `README.md`, `CHANGELOG.md`, and `RiftManager.md`.

Bug Fixes
  - URLs / Double-Slash Embed URLs: Fixed double slashes in embed URLs across navigation, detail, and TFT parsers.
  - Scraper / Hall of Legends 404 Storm: Eliminated false-positive JS asset paths (`this.svg`, `e.svg`, `window.webp`, `.svg`, `.json`, `image.jpg`, and `./icon-*.svg` module-map keys), saving ~20–30 seconds per event.
  - Scraper / Woff2-Less Nuxt Embeds: Fixed woff2-only CDN base discovery silently returning null for Nuxt embeds without woff2 fonts.
  - Stability / Event Processing & Legacy Cleanup: Fixed `IsMainFile` aborting entire events, prevented `_downloadedAssets` leaking across events, and removed obsolete root-level WPF `MainWindow` duplicates.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.1.0.2

HOTFIX UPDATE
This update focuses on improving asset detection and organization for complex events with parameterized Riot CDN URLs.

Bug Fixes
  - DetailPageParser / Parameterized CDN Asset Detection: Fixed additional asset detection to handle Riot CDN URLs with query parameters (e.g. `?accountingTag=LoL`) by checking `Uri.LocalPath` instead of raw strings so `.png`, `.jpg`, and `.svg` assets are properly discovered and downloaded.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.1.0.1

HOTFIX UPDATE
This update focuses on fine-tuning the HUD interface and improving the organization of downloaded assets for complex multi-comic events.

Improvements
  - Storage / Hierarchical Asset Organization: Added automatic subfolder creation based on `MetagameId` (e.g. `/Assets/Event/MetagameId/`) to keep multiple comics cleanly separated.
  - Dialogs / Link Selection Engine: Redesigned the link selection dialog with high-density Studio Cards and an auto-resizable horizontal layout.
  - UI / Context Links, Banner & Sidebar Polish: Formatted context links cleanly in one line, removed technical ID overlays from the hero banner, and refined sidebar alignment.

Bug Fixes
  - UI / Event Selection & Dialog XAML: Fixed a read-only property binding crash when selecting an event, fixed XAML parsing errors in the link selection dialog, and pointed interactive log links directly to the comic subfolder.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.1.0.0

MAJOR UPDATE
This major update introduces a complete HUD visual redesign and adds Teamfight Tactics (TFT) event tracking via the Riot Client Config API.

New Features
  - Discovery / TFT Event Tracking: Integrated the Riot Client Config API to discover and scrape active Teamfight Tactics events.
  - UI / HUD Visual Overhaul: Introduced a full Sidebar + Content desktop HUD layout with centralized `ApplicationInfos` versioning.

Improvements
  - UI / Technical Metadata & Window Chrome: Surfaced event types and navigation IDs in the event details panel, redesigned the hero banner, and improved embed URL locale resolution.

Bug Fixes
  - XAML & Runtime Stability: Fixed invalid `LetterSpacing` build errors, runtime BAML resource exceptions, hero banner corner clipping, and double-slash regional event paths.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.0.0.4

HOTFIX UPDATE
This hotfix addresses critical compatibility issues with new Riot Games asset CDNs and improves event processing efficiency.

Improvements
  - Catalogs / Dynamic Discovery & Lazy Probing: Added dynamic catalog discovery (`comics-pipeline-4` + deploy hashes), deferred catalog scraping until link selection, and filtered bundles using full-event context.
  - Audio / Deep-Search Discovery & Classification: Implemented universal deep-search audio discovery across extracted JSONs and automatic classification into `AudioLocales` and `SoundFX`.

Bug Fixes
  - Catalogs / Legacy Paths & BinToJson: Fixed 404 errors on static `/Comic/` paths, resolved catalogs per user-selected link, fixed `BinToJson.exe` argument handling, and preserved shared thematic bundles.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.0.0.3

HOTFIX UPDATE
This hotfix improves asset extraction reliability and resolves crashes on specific event pages.

Improvements
  - Parsers / Recursive Image Extraction: Added recursive asset URL extraction in `DetailPageParser` restricted to image files.

Bug Fixes
  - Discovery / Events Without Detail Pages & Worlds Assets: Fixed events without detail pages being omitted and fixed a crash on `lolesports.com` Worlds assets.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.0.0.2

HOTFIX UPDATE
Small hotfix release adding manifest support for Riot Games' new title.

New Features
  - Manifests / 2XKO Support: Added the manifest URL to fetch assets for Riot's 2XKO.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.0.0.1

HOTFIX UPDATE
Small hotfix release introducing the interactive log alongside manifest anti-spam protection and localization improvements.

New Features
  - Console / Interactive Log: Added clickable folder paths in the log upon finishing event or manifest downloads.
  - Manifests / Anti-Spam & 2XKO Assets: Added download cooldown protection, 2XKO manifest support, and general language fallback for missing localizations.

Bug Fixes
  - UI / Event List Table: Fixed a visual rendering error in the List of Events table.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager - Patch Notes | v1.0.0.0

INITIAL RELEASE
RiftManager is a desktop application designed to track and download assets from Riot Games web events for League of Legends.

What's new?
  - Riot Web Event Tracking: Automatic discovery and downloading of images, Unity bundles, and web assets from Riot Games League of Legends events.
