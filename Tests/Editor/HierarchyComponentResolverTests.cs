using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace HierarchyEnhancer.Editor.Tests
{
    public class HierarchyComponentResolverTests
    {
        [Test]
        public void SelectableWinsOverGraphic()
        {
            GameObject go = CreateUiObject(typeof(Image), typeof(Button));
            try
            {
                Assert.That(HierarchyComponentResolver.GetMainComponent(go), Is.TypeOf<Button>());
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void ScrollRectWinsOverGraphic()
        {
            GameObject go = CreateUiObject(typeof(Image), typeof(ScrollRect));
            try
            {
                Assert.That(HierarchyComponentResolver.GetMainComponent(go), Is.TypeOf<ScrollRect>());
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [TestCase(ComponentKind.Graphic)]
        [TestCase(ComponentKind.Canvas)]
        [TestCase(ComponentKind.Layout)]
        [TestCase(ComponentKind.None)]
        public void ResolvesRemainingPriorityLevels(ComponentKind kind)
        {
            GameObject go = kind switch
            {
                ComponentKind.Graphic => CreateUiObject(typeof(Image)),
                ComponentKind.Canvas => CreateUiObject(typeof(Canvas)),
                ComponentKind.Layout => CreateUiObject(typeof(HorizontalLayoutGroup)),
                _ => CreateUiObject(),
            };

            try
            {
                Component result = HierarchyComponentResolver.GetMainComponent(go);
                switch (kind)
                {
                    case ComponentKind.Graphic:
                        Assert.That(result, Is.TypeOf<Image>());
                        break;
                    case ComponentKind.Canvas:
                        Assert.That(result, Is.TypeOf<Canvas>());
                        break;
                    case ComponentKind.Layout:
                        Assert.That(result, Is.TypeOf<HorizontalLayoutGroup>());
                        break;
                    default:
                        Assert.That(result, Is.Null);
                        break;
                }
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private static GameObject CreateUiObject(params System.Type[] components)
        {
            var all = new System.Type[components.Length + 1];
            all[0] = typeof(RectTransform);
            components.CopyTo(all, 1);
            return new GameObject("UI", all);
        }

        public enum ComponentKind
        {
            Graphic,
            Canvas,
            Layout,
            None,
        }
    }
}
