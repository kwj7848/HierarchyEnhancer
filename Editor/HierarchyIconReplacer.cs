using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HierarchyEnhancer.Editor
{
    [InitializeOnLoad]
    static class HierarchyIconReplacer
    {
        static HierarchyIconReplacer()
        {
            // Clean up icons set by SetIconForObject from previous approach
            EditorApplication.delayCall += () =>
            {
                foreach (var rt in Object.FindObjectsOfType<RectTransform>())
                {
                    var go = rt.gameObject;
                    if (EditorGUIUtility.GetIconForObject(go) != null)
                    {
                        EditorGUIUtility.SetIconForObject(go, null);
                        EditorUtility.ClearDirty(go);
                    }
                }
            };

            EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
        }

        static void OnHierarchyGUI(int instanceID, Rect selectionRect)
        {
            if (EditorUtility.InstanceIDToObject(instanceID) is not GameObject go)
                return;

            if (!go.TryGetComponent<RectTransform>(out _))
                return;

            var component = GetMainComponent(go);
            if (component == null)
                return;

            var icon = EditorGUIUtility.ObjectContent(component, component.GetType()).image;
            if (icon == null)
                return;

            var iconRect = new Rect(selectionRect.x, selectionRect.y, 16, 16);
            EditorGUI.DrawRect(iconRect, GetBackgroundColor(instanceID));
            GUI.DrawTexture(iconRect, icon);
        }

        static Color GetBackgroundColor(int instanceID)
        {
            bool isSelected = Selection.Contains(instanceID);

            if (!isSelected)
            {
                return EditorGUIUtility.isProSkin
                    ? new Color32(56, 56, 56, 255)
                    : new Color32(200, 200, 200, 255);
            }

            bool isFocused = EditorWindow.focusedWindow != null
                && EditorWindow.focusedWindow.GetType().Name.Contains("Hierarchy");

            if (EditorGUIUtility.isProSkin)
                return isFocused ? new Color32(44, 93, 135, 255) : new Color32(77, 77, 77, 255);

            return isFocused ? new Color32(58, 114, 214, 255) : new Color32(174, 174, 174, 255);
        }

        static Component GetMainComponent(GameObject go)
        {
            // Priority 1: Selectable (Button, Toggle, Slider, InputField, Dropdown, Scrollbar)
            var selectable = go.GetComponent<Selectable>();
            if (selectable != null)
                return selectable;

            // Priority 2: ScrollRect
            var scrollRect = go.GetComponent<ScrollRect>();
            if (scrollRect != null)
                return scrollRect;

            // Priority 3: Graphic (Image, RawImage, Text, TextMeshProUGUI)
            var graphic = go.GetComponent<Graphic>();
            if (graphic != null)
                return graphic;

            // Priority 4: Canvas
            var canvas = go.GetComponent<Canvas>();
            if (canvas != null)
                return canvas;

            // Priority 5: LayoutGroup (HorizontalLayoutGroup, VerticalLayoutGroup, GridLayoutGroup)
            var layoutGroup = go.GetComponent<LayoutGroup>();
            if (layoutGroup != null)
                return layoutGroup;

            // Fallback: no match, show original cube
            return null;
        }
    }
}
