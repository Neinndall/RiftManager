>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.2.0.0

MAJOR UPDATE
This major release completely rebuilds RiftManager on Avalonia UI 11 and .NET 10 with a modern Obsidian + Hextech Studio interface (aligned with PakForge) and overhauls event scraping and routing from head to toe. Audited against the Hall of Legends 2026 application.log (120 JS paths detected, 30+ 404s) and real Nuxt embed HTML, it introduces a Welcome Dashboard, sidebar search and category filters, Manual URL Scraping, an integrated Downloaded Assets Browser with live image preview, a PakForge-style collapsible Output Console, live download progress with Cancellation support, discovery-based CDN and catalog detection, strict EmbedWeb asset filtering, and explicit per-type routing (Normal / EmbedWeb / UnityCatalog).

New Features
  - Avalonia UI 11 & Obsidian Studio Redesign / Migrated the desktop interface from WPF to Avalonia UI 11.2.5 (with Inter typography and CommunityToolkit.Mvvm), introducing a sleek dark Obsidian + Hextech Gold/Cyan workbench with a PakForge-style IDE menu bar (File, Events, Tools, View) and quick actions, resizable sidebar, crisp rounded Hero Card with tabbed event inspector, and live status bar.
  - Welcome Dashboard / Added a home dashboard when no event is selected displaying live KPI counters (Active Events, League of Legends, Teamfight Tactics, and On Disk) alongside one-click quick actions.
  - Smart Sidebar Search & Filter Pills / Added instant search across event titles, navigation IDs, and pipeline types, filter pills (All, LoL, TFT, Unity, Embed), color-coded source and pipeline badges, and green on-disk indicators for already-downloaded events.
  - Manual URL Scraper / Added a Scrape URL toolbar action and modal dialog to paste any custom Riot embed, metagame, or comic URL (e.g. embed.rgpub.io) and run it directly through the catalog/embed scraping pipeline.
  - Downloaded Assets Browser & Image Preview / Added a dedicated Downloaded Assets tab inside every event showing all extracted local files with filter search, color-coded category badges (IMG, SVG, AUD, VID, BNDL, DATA), file sizes, double-click launch, Reveal in Explorer, and a live image preview canvas.
  - PakForge-Style Output Console / Replaced the legacy RichTextBox log with a resizable, collapsible bottom console featuring discrete timestamps, color-coded severity badges (INF, OK, WRN, ERR), clickable folder hyperlinks, line counter, and one-click Copy and Clear actions.
  - Live Download Progress & Cancellation / Added live status-bar progress reporting across catalog probing, bundle downloads, extraction, audio scanning, and embed scraping, with a Cancel button powered by CancellationToken.
  - Interactive Event Links & Hero Actions / Added one-click Copy ID, Copy URL, Open in Browser, and Open Folder actions directly inside the redesigned Hero Card and Overview tab, backed by async cached hero banner loading.
  - URL Normalizer / Added UrlNormalizer (Utils/UrlNormalizer.cs) as a single URL normalization point ({locale}/{bcplocale} -> en-us, double-slash collapsing, and trailing slash handling), eliminating malformed URLs such as ...embed-2026//.
  - Explicit Event Routing / Added EventType (Models/EventDetails.cs) with RefreshType() assigned during coordination (merged links), TFT discovery, and after catalog probing (EmbedWeb -> UnityCatalog upgrade), surfaced in the UI via DisplayType.

Improvements
  - Clean MVVM Architecture / Reorganized the codebase into dedicated Models/, Parsers/, Services/, Views/ (with Views/Dialogs/ and Views/ViewModels/), Styles/, and Utils/ directories, decoupling business logic cleanly from the presentation layer.
  - Redesigned Link Selection Dialog / Rebuilt LinkSelectionDialog in Avalonia with Obsidian Studio Cards, MetagameId badges, and responsive layout for multi-comic events.
  - Discovery-Based WebScraper / Discover CDN base URLs via __NUXT__.cdnURL > preload/script > legacy woff2, and detect catalog.bin by direct reference in HTML before title guessing (comics-pipeline-N, play/minigame only as fallback with HEAD-check), returning null for pure EmbedWeb events without a Unity catalog.
  - Stricter EmbedAssetScraper / Kept the root app.* dist scope (with vendors/commons/runtime verified asset-free on HoL 2026), upgraded JS parsing to 3 phases (webpack n.p+"...", absolute assetcdn, and strictly filtered relative paths), added relative url() CSS parsing skipping data:/blob:, switched to warn-and-skip instead of throwing, and added a per-event deduplication set.
  - DetailPageParser Media Support / Expanded recursive asset extraction to support .webp, .jpeg, .gif, .webm, .mp4, .ogg, and .mp3 extensions in addition to .png, .jpg, and .svg.
  - Parallel Event Coordination / Updated EventCoordinator to fetch detail pages in parallel (SemaphoreSlim 6) with 100% lazy catalog probing (no eager fetch at startup) and a Refresh toolbar button to reload events without restarting.
  - Generalized Catalog Filtering / Expanded CatalogParser keyword filtering from comics_assets_mc_* to comics_*, play_*, and minigame_* bundles.
  - Shared HttpClient in BundleService / Switched BundleService to the shared injected HttpClient with User-Agent support (preventing socket exhaustion) and added an empty-bin validation check.
  - RiotAudioLoader Discovery / Added a recursive directory scan fallback (beyond Comics/ TopDirectoryOnly) and a more robust CleanBaseUrl implementation.
  - Unified AssetDownloader / Consolidated three duplicated download blocks into a single DownloadFileCoreAsync core method.
  - Normalization & SVG Finder / Made NormalizeAssetName case-insensitive and simplified the Finder inline SVG regex.
  - .NET 10 Migration / Migrated the application target framework from net8.0-windows to net10.0 on Avalonia UI 11.
  - Documentation, Branding & Changelog / Redesigned the RiftManager application icon (Obsidian + Hextech Gold/Cyan transparent PNG and multi-resolution ICO), wrote a full GitHub README.md, updated RiftManager.md to reflect the Avalonia 11 MVVM architecture, migrated the changelog to PakForge-style English CHANGELOG.md, and removed legacy changelogs.txt.

Bug Fixes
  - Double-Slash Embed URLs / Fixed double slashes in embed URLs across navigation, detail, and TFT parsers.
  - Hall of Legends 404 Storm / Eliminated false-positive JS asset paths (this.svg, e.svg, window.webp, .svg, .json, image.jpg, and ./icon-*.svg module-map keys), saving roughly 20-30 seconds per event.
  - Woff2-Less Nuxt Embeds / Fixed woff2-only CDN base discovery silently returning null for Nuxt embeds without woff2 fonts.
  - Event Processing Stability / Fixed IsMainFile throwing and aborting entire events, and prevented _downloadedAssets from leaking across events.
  - Duplicate MainWindow Cleanup / Removed obsolete root-level MainWindow.xaml and MainWindow.xaml.cs duplicates left after moving to Views/, restoring a clean WPF build.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.1.0.2

HOTFIX UPDATE
This update focuses on improving asset detection and organization for complex events with parameterized Riot CDN URLs.

Bug Fixes
  - Parameterized CDN Asset Detection / Fixed additional asset detection in DetailPageParser to handle Riot CDN URLs with query parameters (e.g. ?accountingTag=LoL) by checking Uri.LocalPath instead of raw strings so .png, .jpg, and .svg assets are properly discovered and downloaded.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.1.0.1

HOTFIX UPDATE
This update focuses on fine-tuning the HUD interface and improving the organization of downloaded assets for complex multi-comic events.

Improvements
  - Hierarchical Asset Organization / Added automatic subfolder creation based on MetagameId (e.g. /Assets/Event/MetagameId/) to keep multiple comics cleanly separated.
  - Link Selection Engine / Redesigned the link selection dialog with high-density Studio Cards and an auto-resizable horizontal layout.
  - Compact Context Links / Formatted context links in a single-line "- Title | MetagameId (URL)" layout.
  - Banner Sanitization / Removed technical ID overlays from the hero banner for a cleaner presentation.
  - Sidebar & Technical Panel Polish / Refined sidebar alignment (28 px) and simplified the technical metadata panel.

Bug Fixes
  - Event Selection Crash / Fixed a critical read-only property binding crash when selecting an event.
  - Selection Dialog XAML / Fixed XAML parsing errors in the link selection dialog.
  - Interactive Log Paths / Updated the interactive log to point directly to the specific comic subfolder.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.1.0.0

MAJOR UPDATE
This major update introduces a complete HUD visual redesign and adds Teamfight Tactics (TFT) event tracking via the Riot Client Config API.

New Features
  - TFT Event Tracking / Integrated the Riot Client Config API to discover and scrape active TFT events.
  - HUD Visual Overhaul / Introduced a full Sidebar + Content desktop HUD layout.
  - Smart Versioning / Centralized application identity via ApplicationInfos driven directly from project metadata.

Improvements
  - Technical Metadata / Surfaced event types and navigation IDs in the event details panel.
  - Hero Banner & Window Chrome / Redesigned the hero banner and adopted native window styling for better OS behavior and stability.
  - Embed URL Resolution / Improved embed URL resolution, including locale placeholder handling.

Bug Fixes
  - XAML Build Fixes / Fixed XAML build errors caused by invalid LetterSpacing and panel Padding attributes.
  - Runtime BAML Exceptions / Fixed pack URI and resource initialization order exceptions at runtime.
  - Banner Image Overflow / Fixed image overflow clipping on rounded hero banner corners.
  - Regional Event Paths / Fixed double-slash URL formatting bugs in regional event paths.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.0.0.4

HOTFIX UPDATE
This hotfix addresses critical compatibility issues with the new Riot Games asset CDNs and improves the efficiency of event processing.

Improvements
  - Dynamic Catalog Discovery / Added dynamic catalog discovery using comic numbers (comics-pipeline-4) and deploy hashes for new Riot folder structures.
  - Deep-Search Audio Discovery / Implemented universal deep-search audio discovery across extracted JSON files regardless of structure.
  - Automatic Audio Classification / Classified voice, SFX, and music files into Riot CDN folders (AudioLocales / SoundFX).
  - Lazy Catalog Scraping / Deferred catalog scraping until comic selection for faster startup and fewer network requests.
  - Full-Event Bundle Filtering / Filtered bundles using the full event context so shared thematic bundles are preserved.

Bug Fixes
  - Legacy Catalog Paths / Fixed 404 errors caused by outdated static /Comic/ catalog paths.
  - Per-Link Catalog Resolution / Fixed catalog reuse across comics so catalogs now resolve per user-selected link.
  - BinToJson Execution / Fixed BinToJson.exe argument handling and case-sensitive resource path issues.
  - Shared Thematic Bundles / Fixed shared thematic bundles being skipped during filtering.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.0.0.3

HOTFIX UPDATE
This hotfix focuses on improving asset extraction reliability and resolving critical crashes on specific event pages.

Improvements
  - Recursive Asset Extraction / Added recursive asset URL extraction in DetailPageParser.
  - Image-Only Asset Filtering / Restricted asset downloads to image files to avoid downloading web pages.

Bug Fixes
  - Events Without Detail Pages / Fixed events without a details page being omitted from the event list.
  - Worlds Asset Crash / Fixed a crash on lolesports.com assets when downloading Worlds event resources.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.0.0.2

HOTFIX UPDATE
Small hotfix release adding the manifest URL for Riot Games' new title.

New Features
  - 2XKO Manifest Support / Added the manifest URL to fetch assets for Riot's new game (2XKO).

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.0.0.1

HOTFIX UPDATE
Small hotfix release introducing the interactive log alongside several important fixes and manifest improvements.

New Features
  - Interactive Log / Added clickable folder paths in the log upon finishing event or manifest downloads.
  - Manifest Anti-Spam / Added download cooldown protection for Riot manifest downloads.
  - 2XKO Manifest Assets / Added support for fetching manifest assets for Riot's new game (2XKO).
  - General Localization Fallback / Switched missing localizations to the general language fallback.

Bug Fixes
  - Event List Table / Fixed a visual rendering error in the List of Events table.

>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

RiftManager | v1.0.0.0

INITIAL RELEASE
RiftManager is a WPF desktop application designed to track and download assets from Riot Games web events for League of Legends.

What´s new?

  - Riot Web Event Tracking / Automatic discovery and downloading of images, Unity bundles, and web assets from Riot Games League of Legends events.
