using System;
using HarmonyLib;
using Redux.ExtraModTypes;

namespace Astrogation
{
    public class Astrogation : KerbalMod
    {
        private Harmony? _harmony;
        private ManeuverNodeWindow? _maneuverNodeWindow;

        public override void OnPreInitialized()
        {
            AstrogationLog.Info("OnPreInitialized");
        }

        public override void OnInitialized()
        {
            AstrogationLog.Info("OnInitialized");
            try
            {
                _harmony = new Harmony("Astrogation");
                _harmony.PatchAll(typeof(Astrogation).Assembly);
                _maneuverNodeWindow = ManeuverNodeWindow.Create();
            }
            catch (Exception ex)
            {
                AstrogationLog.Error($"Initialization failed: {ex}");
            }
        }

        public override void OnPostInitialized()
        {
            AstrogationLog.Info("OnPostInitialized");
        }

        public void OnDestroy()
        {
            AstrogationLog.Info("OnDestroy");
            if (_maneuverNodeWindow) Destroy(_maneuverNodeWindow);
            _harmony?.UnpatchAll(_harmony.Id);
            _harmony = null;
        }
    }
}
