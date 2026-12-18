[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.Text?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.Text?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Text/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.Text/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Text/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.Text/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Text/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Plain Text Previews and Searchable Excerpts

A catalog entry for a text file usually tells you only its name and size. This plugin reads the
beginning of every text file you add and keeps a short, searchable copy of it with the entry, along
with plain facts about the file: its text encoding, line endings, line and character counts, and,
for Markdown, the first heading as a title. It also draws a picture of those opening lines, so text
entries get a thumbnail instead of a blank tile. Your files are only ever read, never rewritten, and
markup is stored and shown as plain text rather than rendered.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Plain Text Previews and Searchable Excerpts" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

Version 0.1.5 and later need SkyCD 3.0.3 or newer.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.Text.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Text/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the contents of `lib/` into a new folder
   under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**). The package
   carries the text-rendering library and its native runtimes, so the extracted folder is large.
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Tagged releases also publish the same package to the SkyCD GitHub Packages NuGet feed.

## Usage

1. Add text files to a catalog: drag them onto the catalog window, or press **F2** (**Add**) to open
   **Add To List** and add a folder of text files. While SkyCD imports them it reports
   *Reading media metadata…*; only the leading part of each file is decoded, so a huge log stays quick.
2. Select an imported file and press **Alt+Enter** (**Properties**). The preview panel shows the
   rendered page of the opening lines, and the property list now carries:
   - `TextExcerpt`: the first 8192 characters of the file, as plain text;
   - `Encoding`: for example `utf-8`, `utf-16le`, `windows-1252` or `iso-8859-1`;
   - `LineEndings`: `lf`, `crlf`, `cr` or `mixed`;
   - `LineCount`, `CharacterCount` and `TextKind`, the file category (`text`, `markdown`, `csv`,
     `structured` or `source`);
   - `Title`: the first Markdown heading, when the file is Markdown, so `# Release notes` is stored
     as `Release notes`.
3. Search by content: **Edit → Advanced find…**, add a **Custom property** condition keyed
   `TextExcerpt` with the *contains* comparison and a phrase such as `connection refused`, and every
   log or note holding that phrase comes back.
4. Switch the catalog to **Tiles** or **List** view to see the generated thumbnails beside the file
   names.

Only the first 16 MB of a file is decoded and files above 64 MB are refused; anything that is mostly
binary control characters is refused too rather than shown as gibberish. When a file is refused,
SkyCD reports the reason as a warning during the import.

### Supported files

44 extensions on an allow-list: plain text (`.txt`, `.text`, `.log`), Markdown and reStructuredText
(`.md`, `.markdown`, `.rst`), tabular and configuration files (`.csv`, `.tsv`, `.ini`, `.cfg`,
`.conf`, `.properties`, `.yaml`, `.yml`, `.toml`, `.json`, `.xml`) and source code (`.c`, `.h`,
`.cpp`, `.hpp`, `.cs`, `.java`, `.kt`, `.py`, `.rb`, `.go`, `.rs`, `.js`, `.mjs`, `.cjs`, `.ts`,
`.tsx`, `.jsx`, `.css`, `.scss`, `.html`, `.htm`, `.sh`, `.bash`, `.ps1`, `.bat`, `.sql`, `.php`).
Office documents and other zipped or compound formats are deliberately not parsed.

## License

[MIT](LICENSE). Bundled dependencies retain their own licenses:

- [UTF.Unknown](third-party-licenses/UTF.Unknown) (MPL-1.1)

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.Text/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK; check out [SkyCD](https://github.com/SkyCD/SkyCD) at `main`
  under `.host/SkyCD` (or point the MSBuild property `SkyCDHostRoot` at that checkout);
  restore requires access to the SkyCD GitHub Packages feed.
- Build and test: `dotnet build src/SkyCD.Plugin.Metadata.Text -c Release` and
  `dotnet test tests/SkyCD.Plugin.Metadata.Text.Tests -c Release`. Add `--locked-mode` to restore
  against the committed `packages.lock.json`.