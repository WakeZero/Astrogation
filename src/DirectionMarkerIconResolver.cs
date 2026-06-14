using System.Reflection;
using KSP.UI.Binding;
using KSP.UI.Binding.Widget;
using KSP.UI.Flight;
using UnityEngine;

namespace Astrogation
{
    internal static class DirectionMarkerIconResolver
    {
        private static readonly FieldInfo? NavMarkerImageMarkerIconField = typeof(UIValue_ReadObject_NavMarker)
            .GetField("_imageMarkerIcon", BindingFlags.Instance | BindingFlags.NonPublic);

        /// <summary>
        /// Resolves sprites from the live flight navball. KSP initializes these marker sprites with
        /// the HUD, so callers should retry later if this returns null during startup.
        /// </summary>
        public static Sprite? ResolveSprite(DirectionMarker marker)
        {
            if (marker is DirectionMarker.TimeMinus or DirectionMarker.TimePlus)
            {
                return GetTimeMarkerSprite();
            }

            var navball = Object.FindAnyObjectByType<UIWidget_indicator_navball>(
                FindObjectsInactive.Exclude);
            if (navball == null)
            {
                return null;
            }

            var navMarker = marker switch
            {
                DirectionMarker.Retrograde => navball.RetrogradeMarker,
                DirectionMarker.Prograde => navball.ProgradeMarker,
                DirectionMarker.AntiNormal => navball.AntiNormalMarker,
                DirectionMarker.Normal => navball.NormalMarker,
                DirectionMarker.AntiRadial => navball.RadialInMarker,
                DirectionMarker.Radial => navball.RadialOutMarker,
                DirectionMarker.ManeuverTarget => navball.ManeuverMarker,
                _ => null,
            };

            return GetNavMarkerSprite(navMarker);
        }

        private static Sprite? GetTimeMarkerSprite()
        {
            return GetBurnTimerTimeWarpSprite();
        }

        private static Sprite? GetBurnTimerTimeWarpSprite()
        {
            var burnTimer = Object.FindAnyObjectByType<BurnTimerInstrument>(
                FindObjectsInactive.Exclude);
            var timeWarpIcon = burnTimer?.transform.Find("Layout/GRP-Actions/Time Warp/Content/Icon");
            return timeWarpIcon?.GetComponent<UnityEngine.UI.Image>()?.sprite;
        }

        private static Sprite? GetNavMarkerSprite(UIValue_ReadObject_NavMarker? navMarker)
        {
            if (navMarker == null)
            {
                return null;
            }

            if (NavMarkerImageMarkerIconField?.GetValue(navMarker) is UnityEngine.UI.Image markerImage
                && markerImage.sprite != null)
            {
                return markerImage.sprite;
            }

            return null;
        }
    }
}
