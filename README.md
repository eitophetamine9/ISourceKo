<p align="center">
  <img src="wwwroot/images/isourceko-logo.svg" alt="ISourceKO Logo" width="110" />
</p>

# ISourceKO — Academic Source Hub & Student Exchange

<p align="center">
  <a href="https://dotnet.microsoft.com/" target="_blank">
    <img src="https://img.shields.io/badge/.NET_10-512BD4?style=flat&logo=dotnet&logoColor=white" alt=".NET 10" />
  </a>
  <a href="https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor" target="_blank">
    <img src="https://img.shields.io/badge/Blazor_Web_App-512BD4?style=flat&logo=blazor&logoColor=white" alt="Blazor Web" />
  </a>
  <a href="https://learn.microsoft.com/dotnet/csharp/" target="_blank">
    <img src="https://img.shields.io/badge/C%23_13-239120?style=flat&logo=c-sharp&logoColor=white" alt="C#" />
  </a>
  <a href="https://learn.microsoft.com/ef/core/" target="_blank">
    <img src="https://img.shields.io/badge/EF_Core_10-512BD4?style=flat&logo=dotnet&logoColor=white" alt="Entity Framework Core" />
  </a>
  <a href="https://www.sqlite.org/" target="_blank">
    <img src="https://img.shields.io/badge/SQLite-003B57?style=flat&logo=sqlite&logoColor=white" alt="SQLite" />
  </a>
  <a href="https://tailwindcss.com/" target="_blank">
    <img src="https://img.shields.io/badge/Tailwind_CSS_v3-06B6D4?style=flat&logo=tailwind-css&logoColor=white" alt="Tailwind CSS" />
  </a>
  <a href="https://openalex.org/" target="_blank">
    <img src="https://img.shields.io/badge/OpenAlex_API-0F766E?style=flat&logoColor=white" alt="OpenAlex API" />
  </a>
  <a href="https://developer.mozilla.org/docs/Web/HTML" target="_blank">
    <img src="https://img.shields.io/badge/HTML5-E34F26?style=flat&logo=html5&logoColor=white" alt="HTML5" />
  </a>
  <a href="https://nodejs.org/" target="_blank">
    <img src="https://img.shields.io/badge/Node.js-339933?style=flat&logo=node.js&logoColor=white" alt="Node.js" />
  </a>
  <a href="https://isourceko.onrender.com" target="_blank">
    <img src="https://img.shields.io/badge/Live_Demo-Render-46E3B7?style=flat&logo=render&logoColor=0B0D0E" alt="Live Demo on Render" />
  </a>
  <a href="https://isourceko-web-production.up.railway.app" target="_blank">
    <img src="https://img.shields.io/badge/Railway-Expiring_Soon-0B0D0E?style=flat&logo=railway&logoColor=white" alt="Railway Deployment (Expiring Soon)" />
  </a>
</p>

**ISourceKO** is a centralized study and research aggregator designed specifically for university and collegiate students. Instead of searching multiple tabs separately, students enter a topic once and receive consolidated, high-yield results across 12 live academic and educational providers—including **OpenAlex**, **arXiv**, **PubMed**, **Crossref**, **DOAJ**, **Europe PMC**, **ERIC**, **HAL Open Archive**, **Semantic Scholar**, **ScienceDirect**, **YouTube Video Lectures**, and **Student Community Notes**—alongside the source-grounded **SarAI** research desk.

In addition, ISourceKO features a SQLite-persisted **Peer Exchange Archive** where students deposit handwritten notes, formula cheat sheets, diagrams, or study links with zoomable darkroom inspection, peer discussion comments, and device-guarded upvoting.

Live Deployment (Render): **[https://isourceko.onrender.com](https://isourceko.onrender.com)**  
Legacy Deployment (Railway — Expiring Soon): **[https://isourceko-web-production.up.railway.app](https://isourceko-web-production.up.railway.app)**  
Repository: **[https://github.com/eitophetamine9/ISourceKo](https://github.com/eitophetamine9/ISourceKo)**

---

## Release Notes & Patch History

### Version 1.3.1 Patch Notes

> [!NOTE]
> Version 1.3.1 introduces multi-layer content moderation for Peer Notes & Links (text, external URLs, uploaded images, and peer comments), adds device-guarded community reporting with automatic soft-delete hiding, brings **SarAI** into `/community` and `StudyNoteModal`, and renames **Search Hub** to **Research Discovery**.

- **Multi-Layer Peer Content Moderation (`ContentModerationGuard` + `ContentModerationService`)**:
  - Added deterministic scanning with zero-width/control character stripping, leetspeak normalization, severe profanity/harassment/explicit-content detection, spam/repetition filtering, and `ExternalUrl` scheme/domain validation across both UI forms (`/submit`, peer comments) and server repositories (`StudentSubmissionService`, `SupabaseSubmissionService`).
  - Added optional Groq-backed text classification and vision safety checks for uploaded `ImageNote` files with automatic Layer 1 fallback if AI credentials are unset or throttled.
- **Community Flagging & Auto-Hide Threshold (`ReportSubmissionAsync`)**:
  - Added `report_count` across SQLite and Supabase (`database/schema.sql`, `public.student_reports` table with RLS policies), a device-guarded `localStorage` tracking helper (`storage.js`), and a subtle **Flag / Report** button on `StudentSourceCard.razor` that auto-hides submissions via soft delete at 3 reports.
- **SarAI in Peer Study Hall & Navigation Rename**:
  - Added the floating **SarAI** drawer trigger in `/community` (grounded in active filtered notes) and an **Ask SarAI** button inside `StudyNoteModal.razor`.
  - Renamed **Search Hub** to **Research Discovery** across [NavMenu.razor](file:///c:/Users/Erick/ISourceKo/Components/Layout/NavMenu.razor), [Bookmarks.razor](file:///c:/Users/Erick/ISourceKo/Components/Pages/Bookmarks.razor), [Error.razor](file:///c:/Users/Erick/ISourceKo/Components/Pages/Error.razor), [NotFound.razor](file:///c:/Users/Erick/ISourceKo/Components/Pages/NotFound.razor), and docs.

---

### Previous Version Archives

<details>
<summary><strong>Version 1.3 Patch Notes</strong></summary>

> [!NOTE]
> Version 1.3 adds account-free browser session memory to **SarAI**, enables direct answers for study, thesis, and citation questions without requiring a search query first, and refines SarAI's voice into a warm, approachable, emoji-free scholarly companion backed by deterministic multi-layer scope enforcement.

- **Account-Free Session Conversation Memory (`storage.js` + `ResearchAssistantModal.razor`)**:
  - Persists SarAI's conversation thread (up to the last 20 turns) in browser `sessionStorage` (`isourceko_sarai_session_v1`) so chat history survives page navigation and refreshes within the current browser session and clears automatically when the tab closes or when **Clear** is clicked.
  - Passes up to the last 20 sanitized conversation turns (`ChatTurnContext`) to `IResearchAssistantService.AskSourcesAsync(...)` so SarAI retains context for follow-up questions without requiring user accounts.
- **Direct Study, Thesis & Citation Answers (`ResearchAssistantService.cs`)**:
  - Updated SarAI's companion prompt so questions about citation formats (APA 7th, MLA 9th, Chicago 17th, BibTeX), thesis structure (RRL, methodology, problem statement, defense prep), and study concepts receive direct, clear answers right away instead of forcing search queries first—while continuing to prohibit invented titles, authors, DOIs, or `[1]` citations.
- **Friendlier Tone & Multi-Layer Scope Enforcement (`PromptSecurityGuard.cs`)**:
  - Refined SarAI's system prompts and redirect copy into a friendly, encouraging scholarly-tutor voice with a strict zero-emoji rule.
  - Combined deterministic pre-LLM scope gating (`IsWithinAcademicScope`), `temperature = 0.0`, sanitized history turn checks (`SanitizeHistoryTurn`), and post-LLM output verification (`EnforceOutputScope`).

</details>

<details>
<summary><strong>Version 1.2 Patch Notes</strong></summary>

> [!NOTE]
> Version 1.2 rebrands the research assistant to **SarAI** with a custom scholarly fox icon, moves the reading scroll progress bar from the top edge to a subtle right-side vertical rail, and eliminates theme-switcher SSR flash on page reload.

- **SarAI Rebrand & Mascot Icon**:
  - Renamed `AISourceAssistant` to **SarAI** across the Search Hub (`/`), Saved Sources (`/bookmarks`), slide-over chat drawer (`ResearchAssistantModal.razor`), system prompts (`ResearchAssistantService.cs`), and documentation.
  - Added a custom transparent-background scholarly fox icon (`wwwroot/images/sarai-icon.png`) to the **SarAI** triggers, drawer header, and assistant message bubbles.
- **Side-Mounted Reading Scroll Indicator (`App.razor`)**:
  - Moved `#reading-progress` from the top edge (`top-0 left-0`, which resembled a browser page-loading bar) to a subtle vertical rail along the right edge (`right-1.5 top-20 bottom-6`) styled for Parchment, Sepia, and Dark themes.
- **Instant Theme Switcher Sync & Transparent Favicons**:
  - Bound the active theme switcher button state directly to root `html` theme classes (`data-theme-btn`) so Dark/Sepia/Parchment highlights render accurately on first paint without SSR delay.
  - Updated `favicon.svg`, `favicon.png`, and `favicon.ico` to use transparent backgrounds around the official `ISK` crest.

</details>

<details>
<summary><strong>Version 1.1 Patch Notes</strong></summary>

> [!NOTE]
> Version 1.1 introduces portable JSON backup export/import for saved bookmarks and lecture scratchpad notes, replaces hardcoded starter blurbs with dynamically structured discipline study notes, and adds explicit origin badges distinguishing System Premade notes from Peer-Made student contributions.

- **Portable JSON Syllabus Backup & Sharing (`/bookmarks`)**:
  - Added **Export JSON** (`isourceko-syllabus-YYYY-MM-DD.json`) to bundle saved sources (`SourceItem`) together with all browser-saved YouTube lecture scratchpad notes (`VideoNotes`) into a single portable file.
  - Added **Import JSON** upload support on both the Saved Sources header and empty-state screen, allowing users to restore backups after clearing browser cache, migrate across browsers/devices, or share curated reading lists with classmates.
  - Added an interactive **Import Preview** card displaying source and note counts with **Merge (skip duplicates)** or **Replace current list** options.
- **Generated Study Notes & In-App Study Sheet Reader (`/community`)**:
  - Replaced short placeholder descriptions with `StudyNoteGeneratorService`, generating structured, discipline-specific study notes (key equations, comparative tables, lab/clinical protocols, exam pitfalls, and active recall checkpoints) across all 37 academic disciplines.
  - Added `StudyNoteModal` (**Read Note** trigger) providing a distraction-free reader with Copy and Markdown (`.md`) download actions.
  - Added **Written Study Note** (`TextNote`) as a first-class deposit format on `/submit` with 1-click starter templates (*Formula & Equation Sheet*, *Concept Comparison Matrix*, *Lab / Clinical Protocol*).
- **Explicit Provenance Badges (System Premade vs. Made by Peer)**:
  - Added `note_content` and `is_system_generated` columns across SQLite (`StudentSubmissions`), Supabase (`student_submissions`), and domain models.
  - Every card in `/community` and Search Hub now displays an explicit origin badge: **System Premade** (attributed to **ISource Gen**) vs. **Made by Peer** for student-contributed submissions.
  - Added a **Note Origin** filter rail in `/community` (*All Sources*, *Made by Peers Only*, *System Premade Only*).
- **Cloud Peer Comments, Deep-Linking & Clear All**:
  - Added `public.student_comments` in `database/schema.sql` and batched comment retrieval/insertion in `SupabaseSubmissionService` with SQLite fallback.
  - Wired **Read Note** in-place (`StudyNoteModal`) directly from Search Hub (`/`) and Saved Sources (`/bookmarks`), plus shareable `/community?note=<id>` deep-links and a guarded **Clear All** bookmarks action.
- **12 Live Academic & Media Providers (`DOAJ`, `EuropePMC`, `ERIC`, `HAL`)**:
  - Added four keyless, peer-reviewed citable providers alongside OpenAlex, arXiv, PubMed, Crossref, Semantic Scholar, ScienceDirect, YouTube, and Student Community.
- **SarAI (formerly AISourceAssistant) + Prompt Security**:
  - Added the slide-over chat drawer accessible directly on the main page (`/`), in search results, and on Saved Sources (`/bookmarks`), featuring a classic two-sided chat layout (assistant on the left, user on the right), XSS-safe Markdown table/bold/code rendering, and copyable answers.
  - Supports **Source-Grounded Synthesis** (citing retrieved/saved sources with `[N]`) and **Query Helper Mode**, powered by an OpenAI-compatible free-tier model (`openai/gpt-oss-120b` on Groq via `AI__Provider`, `AI__Model`, `AI__Endpoint`, `AI__ApiKey`) with zero app-side rate limiting.
  - Protected by `PromptSecurityGuard` (input sanitization & injection-pattern blocking, XML untrusted-data sandboxing, strict `system`/`user` role separation, XSS-safe output validation, and server-side key isolation).
- **Automated Unit Test Suite (`ISourceKO.Tests`)**:
  - Added xUnit tests covering `CitationFormatter`, `StudyNoteGeneratorService`, `BookmarkService`, and `PromptSecurityGuard`.

</details>

<details>
<summary><strong>Version 1.0.3 Patch Notes</strong></summary>

- **Supabase Cloud Database Integration**:
  - Connected the Student Exchange archive to a high-availability PostgreSQL database on Supabase.
  - Maintained multi-tiered architecture: C# client communicating with Supabase Data API (`GET`, `POST`, `PATCH`) with seamless local SQLite fallback for resilient offline execution.
- **Full Cloud CRUD & Fast Habits**:
  - **Create**: Student notes deposited via `/submit` send `POST /rest/v1/student_submissions` with the action button disabled while saving to ensure idempotency.
  - **Read**: Community Study Hall queries active rows directly from Supabase via `GET /rest/v1/student_submissions` with `.Range(0, 49)`.
  - **Update**: Upvoting increments counters via `PATCH` with local de-duplication guards.
  - **Delete**: Soft-delete marks `deleted_at = now()` without purging records.
- **Performance & Three Fast Habits**:
  - Added PostgreSQL indexes on `field` and `deleted_at` in `database/schema.sql` for instant disciplinary searches.
  - Enforced database-level filtering (`deleted_at is null`) so only required rows traverse the network.
  - Eliminated N+1 query loops by querying entities in single aggregated batches.
- **Security & Row Level Security (RLS)**:
  - Structured `database/schema.sql` with two locks: `GRANT` to anon role and explicit RLS policies (`read_active_notes`, `insert_note`, `update_note`).

</details>

<details>
<summary><strong>Version 1.0.2 Patch Notes</strong></summary>

- **Multi-Source Expansion**: Integrated three major, live academic providers alongside OpenAlex, Semantic Scholar, ScienceDirect, and YouTube:
  - **arXiv API**: High-yield STEM, Math, Physics, and CS preprints with guaranteed open-access full-text PDFs.
  - **PubMed / NCBI E-utilities**: Authoritative biomedical, clinical, nursing, and health sciences index.
  - **Crossref DOI Registry**: Global peer-reviewed academic publication metadata and DOI resolution.
- **Faceted Filtering Toolbar**:
  - **Category Dossier Tabs**: Instant filtering by All Resources, Scholarly Papers & Preprints (with live count badges), Lecture Videos, and Student Notes.
  - **Scholarly Prioritization**: Default ranking elevates peer-reviewed literature and preprints above video media and student notes.
  - **Open Access PDF Filter**: Dedicated 1-click toggle to isolate papers with accessible full-text PDFs.
  - **Publication Recency Filter**: Quick windowing by Any Time, Past Year, Past 3 Years, and Past 5 Years.
  - **Active Filter Indicators**: Clear display of active parameters with 1-click Reset Filters action.
- **Disciplinary Diversity & Subject Expansion**:
  - Expanded collegiate subjects from 21 to 37 disciplines grouped across 6 academic faculties.
  - Added specialized collegiate fields including Data Science & AI, Public Health & Epidemiology, Philippine & Southeast Asian Studies, and Biotechnology.
  - Added faculty-grouped navigation in the search desk subject selector.
- **Direct YouTube URL Recognition & Resolution**: Instant resolution for direct YouTube video URLs via public oEmbed for in-app theater viewing.
  - Query-variant pagination per page and multi-page educational curriculum ensuring 'Load More Sources' reliably streams new video lectures.
- **Dynamic Real-Time Trending Search Tracker**:
  - Automatically records student search inquiries into dedicated analytics repository (`SearchQueryLogs`).
- **37-Discipline Curated Peer Notes Archive**:
  - Overhauled starter submission database to include at least 1 authentic, high-yield study guide across all 37 disciplines.

</details>

<details>
<summary><strong>Version 1.0.1 Patch Notes</strong></summary>

- **Search Scaling & Pagination**: Scaled provider retrieval quotas across OpenAlex, Semantic Scholar, YouTube, and ScienceDirect with on-demand "Load More Sources" pagination.
- **In-App PDF Reader**: Embedded modal reader for open-access papers (`open_access.oa_url`, Semantic Scholar OA PDFs) with 1-click download and citation generation.
- **Lecture Scratchpad & Timestamp Deep-Linking**: Decoupled keystrokes from server SignalR rendering to eliminate cursor jumps and dropped characters. Added automatic timestamp parsing (e.g. `04:15`) that seeks the embedded player directly via `postMessage`.
- **Course Folders & Markdown Study Guide Exporter**: Added subject folder filtering in the saved syllabus and 1-click Markdown (`.md`) export bundling citations, synopses, and lecture scratchpad notes.
- **3-Way Reading Themes**: Instant toggle between Parchment, Warm Sepia (eye-strain relief), and Dark Archive (OLED mode) persisted in `localStorage`.
- **Search Autocomplete**: Live suggestions dropdown matching academic topics and trending queries.

</details>

<details>
<summary><strong>Version 1.0.0 Patch Notes</strong></summary>

- **Live Open-Access Academic Search**: Integrated live OpenAlex (250M+ works, DOIs, open-access PDFs, reconstructed abstracts), Semantic Scholar, YouTube Learning, and ScienceDirect with resilient fallback.
- **SQLite + Entity Framework Core 10 Persistence**: Persistent student submissions, peer discussion comments, and per-browser isolated study syllabus bookmarks.
- **In-App YouTube Lecture Theater**: Distraction-free embedded player (`youtube-nocookie.com`) with a per-video Lecture Scratchpad saved locally.
- **Multi-Format Academic Citation Suite**: Instant copy and `.bib` download in APA 7th, MLA 9th, Chicago 17th, and BibTeX (single source or full saved syllabus).
- **Zoomable Note Darkroom & Upvote Guard**: 50%–300% pan/zoom/rotate note inspector, device-guarded upvoting, and 20 collegiate subjects.
- **Production Security & Deployment**: Multi-stage Docker build, patched SQLite dependencies, server-side image signature checks, and Railway persistent `/data` volume support.

</details>

---

## Database Storage Pattern & Architectural Rationale

In ISourceKO, peer-submitted study guides, formula sheets, and reaction diagrams in `student_submissions` utilize a **Soft Delete** storage pattern (`deleted_at timestamptz`). When a student or administrator removes a study note, the application records a timestamp in `deleted_at` instead of executing an irreversible hard SQL `DELETE`. Because collegiate study materials often accumulate peer discussion comments, upvotes, and bookmarks across multiple student syllabi, soft deletion preserves relational integrity and prevents broken syllabus references. Database-level Row Level Security policies (`using (deleted_at is null)`) and query filters ensure deleted materials are immediately hidden from the active community feed while remaining recoverable for administrative audits or accidental deletion appeals.

---

## Core Capabilities (v1.3.1)

- **Portable JSON Save Files (Export & Import)**:
  - One-click export of saved bookmarks and YouTube lecture scratchpad notes into a portable `.json` archive that prevents browser cache data loss and simplifies sharing study packs with classmates.

- **Cloud Database Persistence with Supabase & Postgrest**:
  - Full CRUD lifecycle (Create, Read, Update upvotes, Soft Delete) powered by a high-availability PostgreSQL database in Southeast Asia (Singapore).
  - Resilient architecture with local SQLite fallback for seamless offline resilience.
- **Three Fast Database Habits**:
  - Filter in the database: Active records and disciplinary filters applied before network transit.
  - Performance indexing on `field` and `deleted_at` columns.
  - Zero N+1 query loops.
- **Search Scaling & "Load More Sources" Pagination**:
  - Scaled OpenAlex, Semantic Scholar, YouTube, and ScienceDirect query quotas with smooth on-demand pagination.
  - Tactile **"Load More Sources"** action fetches subsequent batches without page reloads or layout shift.
- **In-App Distraction-Free PDF Reader**:
  - Embedded PDF reader modal for open-access papers (`open_access.oa_url`, Semantic Scholar OA PDFs) so students never have to jump between browser tabs.
- **Lecture Scratchpad & Clickable Timestamp Deep-Linking**:
  - Embedded YouTube Lecture Theater with decoupled, 60fps client-side note taking.
  - Automatically parses timestamp patterns (e.g., `04:15`, `12:30`) into clickable jump-chips that command the YouTube iframe to seek directly to that second.
- **Study Syllabus Organization & Markdown Guide Exporter**:
  - Sort bookmarks into Course / Subject folders (Computer Science, Mathematics, Biology, etc.).
  - 1-click **"Export Study Guide (.md)"** outputs a publication-grade Markdown revision sheet containing citations, synopses, and student lecture notes ready for Obsidian, Notion, or printing.
- **3-Way Reading Theme Switcher**:
  - Seamless zero-flicker toggle between **Parchment** (default light paper), **Warm Sepia** (reduced eye-strain for long study sessions), and **Dark Archive** (OLED pitch black for late-night dorm research).
- **Search Autocomplete & Recommendation Engine**:
  - Live query autocomplete suggestions matching academic disciplines, trending topics, and collegiate coursework.
- **SQLite Persistence via Entity Framework Core**:
  - Auto-creates and seeds `isourceko.db` on startup using `IDbContextFactory<AppDbContext>`.
  - Persists student submissions, peer discussion comments, upvotes, and saved reading list bookmarks across sessions.
- **Multi-Style Academic Citation Suite**:
  - Formats and copies citations in **APA 7th**, **MLA 9th**, **Chicago 17th**, and **BibTeX** (including one-click `.bib` file export).

---

## Aesthetic Direction: Modern Collegiate Archive

- **Typography**: Editorial two-font pairing:
  - **Display / Headings / Citations**: `Newsreader` (Variable Optical Serif, Google Fonts)
  - **Interface / Metadata / Controls**: `Plus Jakarta Sans` (Geometric Humanist Sans, Google Fonts)
- **Palette**: Archival Bone (`#FBFBF9`), Deep Oxford Ink (`#0C131F`), Tactile Platform Accents (YouTube Crimson `#DC2626`, OpenAlex Teal `#0F766E`, ScienceDirect Ochre `#D97706`, Semantic Scholar Slate-Blue `#0284C7`, Student Evergreen `#059669`, Electric Flame `#FF5400`). Strict zero-purple policy.
- **Dynamic Interactions**:
  - **Scrolling**: Lenis smooth scrolling, GSAP ScrollTrigger staggered masked hero reveals, scroll-velocity kinetic marquee, sticky split-screen telemetry, and top reading progress bar.
  - **Hovering & Clicking**: Magnetic action buttons, card lift, smooth image zoom, checkmark flash on citation copy, and burst animation on upvotes.

---

## Architecture & Tech Stack

- **Framework**: **ASP.NET Core Blazor Web App** (Interactive Server mode).
- **Persistence**: **Entity Framework Core 10** + **SQLite** (`isourceko.db`).
- **Styling**: **Tailwind CSS (v3)** + Semantic HTML5 (zero Bootstrap).
- **Motion**: **Lenis** + **GSAP / ScrollTrigger** (GPU-composited properties only).
- **Language**: **C# 13 / .NET 10**.

---

## Project Directory Structure

```text
ISourceKo/
├── Components/                             # Blazor UI Layer
│   ├── App.razor                           # Root HTML shell linking fonts, motion engine & storage helpers
│   ├── Routes.razor                        # Blazor router and route table
│   ├── _Imports.razor                      # Global Razor namespace imports
│   ├── Layout/                             # Layout components
│   │   ├── MainLayout.razor                # Responsive master layout with sticky masthead & footer
│   │   └── NavMenu.razor                   # Navigation bar with persisted bookmark badge & mobile drawer
│   ├── Pages/                              # Application pages
│   │   ├── Home.razor                      # Multi-Platform Research Discovery, Video Theater & Citation Suite
│   │   ├── Community.razor                 # Student Submissions Study Hall (Peer Notes & Discussions)
│   │   ├── SubmitSource.razor              # Form for students to deposit notes/diagrams or links
│   │   ├── Bookmarks.razor                 # SQLite-persisted syllabus & multi-format bibliography exporter
│   │   ├── NotFound.razor                  # Tailwind styled 404 page
│   │   └── Error.razor                     # Error boundary handler
│   └── Shared/                             # Reusable UI components
│       ├── SearchBar.razor                 # Search desk with segmented corpus toggles & trending chips
│       ├── SourceCard.razor                # Heterogeneous card (Academic dossier + Video theater trigger)
│       ├── StudentSourceCard.razor         # Peer/System note card with origin badge, reader modal & upvote guard
│       ├── StudyNoteModal.razor            # Distraction-free reader for full study notes & .md download
│       ├── ResearchAssistantModal.razor    # SarAI slide-over chat desk with citation chips
│       ├── VideoPlayerModal.razor          # Distraction-free YouTube theater modal with lecture scratchpad
│       ├── CitationModal.razor             # APA 7th / MLA 9th / Chicago 17th / BibTeX generator & .bib export
│       ├── ImageModal.razor                # Zoomable, pannable & rotatable note darkroom inspector
│       ├── PlatformBadge.razor             # Tactile platform badge for each corpus
│       ├── LoadingSkeleton.razor           # Shimmer loading skeleton
│       └── EmptyState.razor                # Placeholder state for zero search results
│
├── Data/                                   # Persistence Layer (EF Core + SQLite)
│   ├── Entities/
│   │   ├── StudentSubmissionEntity.cs      # Student note & link table entity
│   │   ├── StudentCommentEntity.cs         # Peer discussion comments entity
│   │   └── BookmarkEntity.cs               # Saved study syllabus entity
│   ├── AppDbContext.cs                     # Entity Framework Core DbContext & index configurations
│   └── DatabaseInitializer.cs              # Automatic schema initialization & seed data loader
│
├── Models/                                 # Domain Entities & DTOs
│   ├── Enums/
│   │   ├── SourcePlatform.cs               # OpenAlex, ArXiv, PubMed, Crossref, DOAJ, EuropePMC, ERIC, HAL, YouTube, etc.
│   │   ├── SubmissionType.cs               # Link, ImageNote, Document, TextNote
│   │   └── AcademicField.cs                # 37 collegiate subjects across 6 faculties
│   ├── Supabase/
│   │   ├── StudentSubmissionModel.cs       # Postgrest model for student_submissions (+ legacy fallback)
│   │   ├── StudentCommentModel.cs          # Postgrest model for student_comments
│   │   └── BookmarkModel.cs                # Postgrest model for bookmarks
│   ├── BookmarkBackupBundle.cs             # Portable JSON backup DTO for saved sources & video notes
│   ├── SourceItem.cs                       # Normalized entity representing a source across platforms
│   ├── StudentSubmission.cs                # Student-submitted notes/photos/links & comments model
│   ├── SearchQuery.cs                      # Search filter criteria (query, platform, field, sort)
│   └── SearchResponse.cs                   # Search result envelope with metrics and metadata
│
├── Services/                               # Business Logic & External Data Integration
│   ├── Interfaces/
│   │   ├── ISourceAggregatorService.cs     # Multi-provider concurrent query coordinator
│   │   ├── ISourceProvider.cs              # Extensible provider contract
│   │   ├── IStudentSubmissionService.cs    # Student notes, upvotes, soft-delete & comments contract
│   │   ├── IFileStorageService.cs          # Handling uploaded pictures of study notes
│   │   ├── IBookmarkService.cs             # SQLite-backed study bookmarks & JSON import/export contract
│   │   ├── IResearchAssistantService.cs    # SarAI synthesis & query-helper contract
│   │   └── IContentModerationService.cs    # AI-assisted text & image moderation contract
│   ├── Providers/
│   │   ├── OpenAlexSourceProvider.cs       # Live OpenAlex open-access scholarly works connector
│   │   ├── ArXivSourceProvider.cs          # Live arXiv STEM preprints & PDF connector
│   │   ├── PubMedSourceProvider.cs         # Live PubMed / NCBI health sciences connector
│   │   ├── CrossrefSourceProvider.cs       # Live Crossref DOI metadata connector
│   │   ├── DoajSourceProvider.cs           # Live DOAJ open-access peer-reviewed journals connector
│   │   ├── EuropePmcSourceProvider.cs      # Live Europe PMC biomedical & full-text PDF connector
│   │   ├── EricSourceProvider.cs           # Live ERIC education & social sciences connector
│   │   ├── HalSourceProvider.cs            # Live HAL Open Archive multidisciplinary connector
│   │   ├── SemanticScholarSourceProvider.cs# Live Semantic Scholar citation graph connector
│   │   ├── YouTubeSourceProvider.cs        # YouTube Data API v3 & educational video parser
│   │   ├── ScienceDirectSourceProvider.cs  # Elsevier peer-reviewed journal connector
│   │   └── CommunitySourceProvider.cs      # Queries Supabase/SQLite peer & system study notes
│   ├── Security/
│   │   ├── PromptSecurityGuard.cs          # 5-layer prompt injection & XSS output guard
│   │   └── ContentModerationGuard.cs       # Deterministic profanity, URL, obfuscation & spam guard
│   ├── CitationFormatter.cs                # Pure formatter for APA 7th, MLA 9th, Chicago 17th & BibTeX
│   ├── SourceAggregatorService.cs          # Concurrent fan-out & balanced provider interleaving
│   ├── SupabaseSubmissionService.cs        # Supabase Postgrest repository with SQLite fallback
│   ├── StudentSubmissionService.cs         # EF Core SQLite repository for student archive
│   ├── StudyNoteGeneratorService.cs        # Generates structured study sheets & submission templates
│   ├── ResearchAssistantService.cs         # OpenAI-compatible grounded AI service (Groq/OpenRouter)
│   ├── ContentModerationService.cs         # Groq-backed text & image moderation with Layer 1 fallback
│   ├── LocalFileStorageService.cs          # Stores student photos in wwwroot/uploads/
│   └── BookmarkService.cs                  # Write-through cached SQLite bookmark service
│
├── database/
│   └── schema.sql                          # Supabase PostgreSQL DDL, RLS policies & seed data
│
├── ISourceKO.Tests/                        # xUnit Automated Test Suite
│   ├── CitationFormatterTests.cs
│   ├── StudyNoteGeneratorServiceTests.cs
│   ├── BookmarkServiceTests.cs
│   ├── PromptSecurityGuardTests.cs
│   ├── ContentModerationGuardTests.cs
│   └── ContentModerationServiceTests.cs
│
├── Styles/                                 # CSS Source Directory
│   └── tailwind.css                        # Tailwind base directives & micro-interaction components
│
├── wwwroot/                                # Static Web Assets
│   ├── css/tailwind.min.css                # Minified compiled Tailwind CSS bundle
│   ├── js/                                 # Lenis, GSAP, animations & localStorage helpers
│   └── uploads/student-submissions/        # Storage folder for student-uploaded note photos
│
├── appsettings.json                        # Connection string, API keys & file upload quotas
├── package.json                            # Node dependencies (tailwindcss, postcss, autoprefixer)
├── tailwind.config.js                      # Tailwind configuration matching Razor files
├── Program.cs                              # ASP.NET Core DI container, SQLite init & pipeline
└── ISourceKO.csproj                        # .NET project specification
```

---

## Getting Started

### 1. Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (Version 10.0)
- [Node.js](https://nodejs.org/) (Version 18+)

### 2. Compile Tailwind CSS
To build the Tailwind stylesheet:
```bash
npm run build:css
```
Or for live watching during component UI development:
```bash
npm run watch:css
```

### 3. Run the Blazor Web Application
```bash
dotnet run --launch-profile http
```
On first launch, ISourceKO automatically initializes `isourceko.db` with seeded study notes. Navigate to **`http://localhost:5000`** in your browser.

### 4. Run Automated Tests
```bash
dotnet test ISourceKO.Tests/ISourceKO.Tests.csproj -c Release
```

### 5. Optional Environment Variables (Cloud DB & SarAI)
- `Supabase__Url` and `Supabase__Key` — Enable Supabase PostgreSQL persistence for community notes and comments (falls back to SQLite automatically if unset).
- `AI__ApiKey`, `AI__Provider`, `AI__Model`, and `AI__Endpoint` — Enable **SarAI** (defaults to Groq `openai/gpt-oss-120b` via `https://api.groq.com/openai/v1/chat/completions`).

---

## License & Attribution

This repository and codebase are licensed under the **[MIT License](LICENSE)** — Copyright (c) 2026 **John Erick Santizo (`eitophetamine9`)**.

Any use, fork, modification, or redistribution of this repository or substantial portions of its source code must retain the copyright notice and license terms, and give clear credit to **John Erick Santizo ([eitophetamine9](https://github.com/eitophetamine9))** and the original **[ISourceKO](https://github.com/eitophetamine9/ISourceKo)** repository.
