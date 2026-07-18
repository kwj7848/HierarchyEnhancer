using System;
using UnityEngine;
using UnityEngine.UI;

namespace HierarchyEnhancer.Editor
{
    internal static class HierarchyComponentResolver
    {
        internal static Component GetMainComponent(GameObject gameObject)
        {
            if (gameObject == null)
                throw new ArgumentNullException(nameof(gameObject));

            // Priority 1: Button, Toggle, Slider, InputField, Dropdown, Scrollbar.
            var selectable = gameObject.GetComponent<Selectable>();
            if (selectable != null)
                return selectable;

            // Priority 2: Scroll View.
            var scrollRect = gameObject.GetComponent<ScrollRect>();
            if (scrollRect != null)
                return scrollRect;

            // Priority 3: Image, RawImage, Text, TextMeshProUGUI.
            var graphic = gameObject.GetComponent<Graphic>();
            if (graphic != null)
                return graphic;

            // Priority 4: Canvas.
            var canvas = gameObject.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;

            // Priority 5: Horizontal, vertical, and grid layout groups.
            return gameObject.GetComponent<LayoutGroup>();
        }
    }
}
