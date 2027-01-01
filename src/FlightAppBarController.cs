using System;
using KSP.UI.Binding;
using SpaceWarp2.UI.API.Appbar;
using UnityEngine;

namespace Astrogation
{
    internal sealed class FlightAppBarController
    {
        private readonly string _buttonId;
        private readonly string _label;
        private readonly Action<bool> _onVisibilityChanged;
        private UIValue_WriteBool_Toggle? _toggle;
        private bool _hasOpenedWindow;
        private bool _isRegistered;

        public FlightAppBarController(string label, string buttonId, Action<bool> onVisibilityChanged)
        {
            _label = label;
            _buttonId = buttonId;
            _onVisibilityChanged = onVisibilityChanged;
        }

        public bool IsSyncing { get; private set; }
        public bool IsRegistered => _isRegistered;

        /// <summary>
        /// The flight AppBar is created after mod initialization, so registration is delayed until
        /// the navball maneuver sprite is available from the live flight HUD.
        /// </summary>
        public void TryRegister(Sprite? icon, bool currentWindowState)
        {
            if (_isRegistered || icon == null)
            {
                return;
            }

            Appbar.RegisterAppButton(
                _label,
                _buttonId,
                icon,
                isOpen =>
                {
                    if (!isOpen && !_hasOpenedWindow)
                    {
                        return;
                    }

                    _hasOpenedWindow |= isOpen;
                    _onVisibilityChanged(isOpen);
                });

            _isRegistered = true;
            AstrogationLog.Info($"Registered flight AppBar button with maneuver marker icon ({icon.name})");
            Sync(currentWindowState);
        }

        public void Sync(bool value)
        {
            if (_toggle == null)
            {
                _toggle = GameObject.Find(_buttonId)
                    ?.GetComponent<UIValue_WriteBool_Toggle>();
            }

            if (_toggle == null)
            {
                return;
            }

            IsSyncing = true;
            try
            {
                _toggle.SetValue(value);
            }
            finally
            {
                IsSyncing = false;
            }
        }
    }
}
