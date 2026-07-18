# Architecture

```mermaid
flowchart LR
    Draw[Hierarchy item GUI callback] --> Rect{Has RectTransform?}
    Rect -->|no| Default[Keep default icon]
    Rect -->|yes| Cache[Component cache]
    Cache --> Resolver[Priority resolver]
    Resolver --> Icon[Draw component icon]
    Change[Hierarchy changed] --> Clear[Clear cache]
    Clear --> Cache
```

## Priority

1. `Selectable`
2. `ScrollRect`
3. `Graphic`
4. `Canvas`
5. `LayoutGroup`

The resolver is isolated from drawing so the component policy can be tested.
Resolved components, including a no-match result, are cached by GameObject instance
ID and invalidated when Unity reports a hierarchy change.

## Verification

- Unity EditMode tests cover each priority level and no-match behavior.
- CI validates the UPM manifest, asmdef JSON, required files, Unity meta pairs,
  and the public preview asset.
