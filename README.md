# Hierarchy Enhancer

Automatically replaces the default cube icon in Unity's Hierarchy window with the actual UI component icon for any GameObject that has a `RectTransform`.

![preview](Documentation~/preview.png)

## Overview

By default, every GameObject in the Hierarchy shows the same generic cube icon regardless of what it does. This makes it hard to visually scan a UI-heavy hierarchy at a glance.

Hierarchy Enhancer solves this by detecting the most significant UI component on each GameObject and showing that component's icon instead — so a Button looks like a button, an Image looks like an image, and a Canvas looks like a canvas, right in the Hierarchy.

No configuration required. Works automatically as soon as the package is installed.

## Icon Priority

When a GameObject has a `RectTransform`, the icon is chosen by the following priority:

| Priority | Component Type | Covers |
|----------|---------------|--------|
| 1 | `Selectable` | Button, Toggle, Slider, InputField, Dropdown, Scrollbar |
| 2 | `ScrollRect` | Scroll View |
| 3 | `Graphic` | Image, RawImage, Text, TextMeshProUGUI |
| 4 | `Canvas` | Canvas |
| 5 | `LayoutGroup` | HorizontalLayoutGroup, VerticalLayoutGroup, GridLayoutGroup |
| — | *(none matched)* | Original cube icon shown as-is |

GameObjects without a `RectTransform` (3D objects, cameras, lights, etc.) are not affected.

## Install

**Window → Package Manager → + → Add package from git URL...**

```
https://github.com/kwj7848/HierarchyEnhancer.git
```

## Requirements

- Unity 2021.3+
- com.unity.ugui 1.0.0+

## License

[MIT](LICENSE.md)
