# Changelog

All notable changes to `empire-pack-csharp-collection` are documented here, in
the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format. Versions
follow [semver](https://semver.org): patch for a module fix, minor for a new
module or option, major for a removed or renamed module or a removed option.

## [Unreleased]

## [1.0.0]

### Added

- Initial release: 4 C# collection / credential modules.
  - `csharp_collection_searchoutlook`: Flangvik's SearchOutlook — search local
    Outlook mailbox content via COM interop. Source vendored from
    `Flangvik/SearchOutlook` at `5d76194`.
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1427
  - `csharp_collection_stickynotesextract`: V1V1's StickyNotesExtract — extract
    Windows Sticky Notes content from the UWP plum.sqlite database; bundles
    csharp-sqlite. Source vendored from `V1V1/SharpScribbles` at `c3b56b0`.
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1429
  - `csharp_credentials_thunderfox`: V1V1's ThunderFox — Thunderbird + Firefox
    credential, history, cookie, contact, and email extraction; bundles
    csharp-sqlite. Source vendored from `V1V1/SharpScribbles` at `c3b56b0`.
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1428
  - `csharp_credentials_sharpcookiemonster`: riskydissonance's SharpCookieMonster
    — Chrome/Edge cookie extraction via headless remote debugging (BSD-2).
    Source vendored at `e458d1c`. Covers Slack/Teams token extraction use case.
    Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1431

### License notes

- **SearchOutlook** (`Flangvik/SearchOutlook`): no LICENSE file in upstream repo.
  Verify before public release.
- **ThunderFox** and **StickyNotesExtract** (`V1V1/SharpScribbles`): no LICENSE
  file in upstream repo. Verify before public release.
- **SharpCookieMonster** (`riskydissonance/SharpCookieMonster`): BSD-2-Clause.
