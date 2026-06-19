# Changelog — Chroma ATE Converters

## [1.0.0] — 2026-06-19

### Added
- `ChromaTextConverter` — converts Chroma ATE plain-text report files (`.txt`) to WATS UUT reports.
  Ported from legacy `CromaConverters` (note: name typo corrected). Upgraded to SDK-style project.
- `ChromaImporter` — prototype importer for Chroma Access DB (`.mdb`) files via OleDb.
  Migrated as-is from legacy `ChromaImporter`. Converter Host Plugin refactor deferred.
