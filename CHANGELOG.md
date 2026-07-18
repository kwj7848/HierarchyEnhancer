# Changelog

## [0.2.0] - 2026-07-18

### Added
- Component resolver EditMode tests for every documented priority level
- UPM package validation workflow and dependency-free validation script
- Resolver, cache, and invalidation architecture documentation

### Changed
- Cache resolved components until Unity reports a hierarchy change
- Separate component selection policy from hierarchy drawing
- Use the EntityId hierarchy callback on Unity 6000.6+ while preserving the legacy API on earlier supported editors

## [0.1.0] - 2026-03-26

### Added
- Replaces hierarchy cube icon with main UI component icon for GameObjects with RectTransform
- Priority-based component detection: Selectable, ScrollRect, Graphic, Canvas, LayoutGroup
- Falls back to original cube icon when no recognized UI component is found
