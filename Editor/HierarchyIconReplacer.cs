using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace HierarchyEnhancer.Editor
{
    [InitializeOnLoad]
    static class HierarchyIconReplacer
    {
#if UNITY_6000_6_OR_NEWER
        static readonly Dictionary<EntityId, Component> ComponentCache = new Dictionary<EntityId, Component>();
#else
        static readonly Dictionary<int, Component> ComponentCache = new Dictionary<int, Component>();
#endif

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

#if UNITY_6000_6_OR_NEWER
            EditorApplication.hierarchyWindowItemByEntityIdOnGUI += OnHierarchyGUI;
#else
            EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
#endif
            EditorApplication.hierarchyChanged += ComponentCache.Clear;
        }

#if UNITY_6000_6_OR_NEWER
        static void OnHierarchyGUI(EntityId entityId, Rect selectionRect)
        {
            if (EditorUtility.EntityIdToObject(entityId) is not GameObject go)
                return;

            DrawHierarchyItem(go, Selection.Contains(entityId), selectionRect);
        }
#else
        static void OnHierarchyGUI(int instanceID, Rect selectionRect)
        {
            if (EditorUtility.InstanceIDToObject(instanceID) is not GameObject go)
                return;

            DrawHierarchyItem(go, Selection.Contains(instanceID), selectionRect);
        }
#endif

        static void DrawHierarchyItem(GameObject go, bool isSelected, Rect selectionRect)
        {
            if (!go.TryGetComponent<RectTransform>(out _))
                return;

            var component = GetCachedMainComponent(go);
            if (component == null)
                return;

            var icon = EditorGUIUtility.ObjectContent(component, component.GetType()).image;
            if (icon == null)
                return;

            var iconRect = new Rect(selectionRect.x, selectionRect.y, 16, 16);
            EditorGUI.DrawRect(iconRect, GetBackgroundColor(isSelected));
            GUI.DrawTexture(iconRect, icon);
        }

        static Color GetBackgroundColor(bool isSelected)
        {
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

        static Component GetCachedMainComponent(GameObject go)
        {
#if UNITY_6000_6_OR_NEWER
            EntityId instanceId = go.GetEntityId();
#else
            int instanceId = go.GetInstanceID();
#endif
            if (ComponentCache.TryGetValue(instanceId, out Component cached))
                return cached;

            Component resolved = HierarchyComponentResolver.GetMainComponent(go);
            ComponentCache[instanceId] = resolved;
            return resolved;
        }
    }
}
