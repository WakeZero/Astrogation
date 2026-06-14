using KSP.UI.Flight;
using UnityEngine;
using UnityEngine.UIElements;

namespace Astrogation
{
    internal static class BurnTimerAnchor
    {
        private const float Padding = 12f;

        /// <summary>
        /// Converts the Unity UI burn timer screen bounds into UI Toolkit panel coordinates so the
        /// Astrogation window can initially line up with the stock burn timer across resolutions.
        /// </summary>
        public static bool TryApplyInitialPosition(VisualElement panel)
        {
            if (!TryGetBurnTimerScreenRect(out var burnTimerRect))
            {
                return false;
            }

            var width = panel.resolvedStyle.width > 0
                ? panel.resolvedStyle.width
                : 360;

            var uiPanel = panel.panel;
            var panelRoot = uiPanel?.visualTree;
            if (uiPanel == null || panelRoot == null)
            {
                return false;
            }

            var burnTimerTopRight = RuntimePanelUtils.ScreenToPanel(
                uiPanel,
                new Vector2(burnTimerRect.xMax + Padding, Screen.height - burnTimerRect.yMax));
            var burnTimerBottomLeft = RuntimePanelUtils.ScreenToPanel(
                uiPanel,
                new Vector2(burnTimerRect.xMin, Screen.height - burnTimerRect.yMin));
            var anchoredHeight = Mathf.Abs(burnTimerBottomLeft.y - burnTimerTopRight.y);
            var height = anchoredHeight > 0
                ? anchoredHeight
                : panel.resolvedStyle.height > 0
                    ? panel.resolvedStyle.height
                    : 142;

            var panelWidth = panelRoot.resolvedStyle.width;
            var panelHeight = panelRoot.resolvedStyle.height;
            if (panelWidth <= width || panelHeight <= height)
            {
                return false;
            }

            panel.style.height = height;
            panel.style.left = Mathf.Clamp(burnTimerTopRight.x, 0, panelWidth - width);
            panel.style.top = Mathf.Clamp(burnTimerTopRight.y, 0, panelHeight - height);
            panel.style.right = StyleKeyword.Auto;
            panel.style.bottom = StyleKeyword.Auto;
            return true;
        }

        private static bool TryGetBurnTimerScreenRect(out Rect screenRect)
        {
            screenRect = default;

            var burnTimer = Object.FindAnyObjectByType<BurnTimerInstrument>(
                FindObjectsInactive.Exclude);
            if (burnTimer == null || !burnTimer.isActiveAndEnabled || !burnTimer.gameObject.activeInHierarchy)
            {
                return false;
            }

            var rectTransform = FindBurnTimerAnchorRect(burnTimer.transform);
            if (rectTransform == null)
            {
                return false;
            }

            screenRect = GetScreenRect(rectTransform);
            return IsUsableBurnTimerRect(screenRect);
        }

        private static RectTransform? FindBurnTimerAnchorRect(Transform burnTimerRoot)
        {
            var layout = burnTimerRoot.Find("Layout") as RectTransform;
            if (layout != null && layout.gameObject.activeInHierarchy)
            {
                return layout;
            }

            return null;
        }

        private static bool IsUsableBurnTimerRect(Rect rect)
        {
            if (rect.width <= 80 || rect.height <= 40)
            {
                return false;
            }

            if (rect.width >= Screen.width * 0.75f || rect.height >= Screen.height * 0.75f)
            {
                return false;
            }

            return rect.xMax > 0 && rect.yMax > 0 && rect.xMin < Screen.width && rect.yMin < Screen.height;
        }

        private static Rect GetScreenRect(RectTransform rectTransform)
        {
            var corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);

            var canvas = rectTransform.GetComponentInParent<Canvas>();
            var camera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (var i = 0; i < corners.Length; i++)
            {
                var screenPoint = RectTransformUtility.WorldToScreenPoint(camera, corners[i]);
                min = Vector2.Min(min, screenPoint);
                max = Vector2.Max(max, screenPoint);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
