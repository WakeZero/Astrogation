using System.Collections.Generic;
using System.Reflection;
using KSP.Game;
using KSP.Map;
using KSP.Sim.Maneuver;
using UnityEngine;

namespace Astrogation
{
    internal static class ManeuverNodeEditor
    {
        private static readonly Dictionary<System.Guid, GizmoData> EmptyGizmoLookup = new();
        private static readonly FieldInfo? MapManeuverLookupField = typeof(Map3DManeuvers)
            .GetField("_lookupGizmo", BindingFlags.Instance | BindingFlags.NonPublic);

        public static bool TrySetBurnVector(ManeuverNodeData nodeData, Vector3 newBurnVector)
        {
            if (!IsFinite(newBurnVector))
            {
                return false;
            }

            var change = newBurnVector - nodeData.BurnVector;
            if (!IsFinite(change) || change.sqrMagnitude <= 0)
            {
                return false;
            }

            var maneuverProvider = GameManager.Instance?.Game?.SpaceSimulation?.Maneuvers;
            if (maneuverProvider == null)
            {
                AstrogationLog.Warning("Cannot update maneuver burn; maneuver provider was unavailable");
                return false;
            }

            var lookupGizmoValues = GetCurrentMapGizmoValuesOrEmpty();
            AstrogationLog.Info(
                $"Updating maneuver burn via ManeuverProvider.UpdateChangeOnNode (gizmos={lookupGizmoValues.Count}, change={change})");
            maneuverProvider.UpdateChangeOnNode(nodeData, change, lookupGizmoValues);
            return true;
        }

        public static bool TrySetTime(ManeuverNodeData nodeData, double newTime)
        {
            if (!ManeuverTimeFormatter.IsFinite(newTime) || newTime < 0)
            {
                return false;
            }

            var maneuverProvider = GameManager.Instance?.Game?.SpaceSimulation?.Maneuvers;
            if (maneuverProvider == null)
            {
                AstrogationLog.Warning("Cannot update maneuver time; maneuver provider was unavailable");
                return false;
            }

            var lookupGizmoValues = GetCurrentMapGizmoValuesOrEmpty();
            AstrogationLog.Info(
                $"Updating maneuver time via ManeuverProvider.UpdateTimeOnNode (gizmos={lookupGizmoValues.Count}, newTime={newTime:F2})");
            maneuverProvider.UpdateTimeOnNode(nodeData, newTime, lookupGizmoValues);
            return true;
        }

        private static bool IsFinite(Vector3 vector)
        {
            return ManeuverTimeFormatter.IsFinite(vector.x) &&
                   ManeuverTimeFormatter.IsFinite(vector.y) &&
                   ManeuverTimeFormatter.IsFinite(vector.z);
        }

        /// <summary>
        /// `ManeuverProvider` updates downstream map nodes when supplied with the map's private
        /// gizmo lookup. The lookup is absent in some flight states, so an empty collection keeps
        /// burn timer/provider updates working without child-gizmo refreshes.
        /// </summary>
        private static Dictionary<System.Guid, GizmoData>.ValueCollection GetCurrentMapGizmoValuesOrEmpty()
        {
            var mapView = Object.FindAnyObjectByType<Map3DView>(FindObjectsInactive.Include);
            var maneuverManager = mapView?.ManeuverManager;
            if (maneuverManager == null)
            {
                return EmptyGizmoLookup.Values;
            }

            var lookup = MapManeuverLookupField?.GetValue(maneuverManager) as Dictionary<System.Guid, GizmoData>;
            return lookup?.Values ?? EmptyGizmoLookup.Values;
        }
    }
}
