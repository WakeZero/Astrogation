using KSP.Game;
using KSP.Sim.Maneuver;
using UitkForKsp2.API;
using UnityEngine;
using UnityEngine.UIElements;

namespace Astrogation
{
    public class ManeuverNodeWindow : MonoBehaviour
    {
        internal const string ToolbarFlightButtonID = "BTN-AstrogationFlight";

        private VisualElement? _rootElement;
        
        private VisualElement? _maneuverPanel;
        private TextField? _progradeField;
        private TextField? _normalField;
        private TextField? _radialField;
        private TextField? _startTimeField;
        private FlightAppBarController? _appBar;
        private ManeuverWindowDragController? _dragController;
        private readonly ManeuverNodeWindowUi _ui = new();
        
        private ManeuverNodeData? _currentNodeData;
        private bool _isUserHidden;
        private bool _hasAppliedInitialPosition;
        private bool _hadActiveManeuverNode;

        private Vector3 CurrentNodeVector => _currentNodeData?.BurnVector ?? Vector3.zero;

        private bool _isWindowOpen;
        public bool IsWindowOpen
        {
            get => _isWindowOpen;
            set
            {
                if (_isWindowOpen == value && _maneuverPanel != null)
                {
                    SyncToolbarButtonState(value);
                    return;
                }

                _isWindowOpen = value;
                if (_maneuverPanel != null)
                {
                    if (_rootElement != null) _rootElement.style.display = DisplayStyle.Flex;
                    _maneuverPanel.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
                }
                else if (_rootElement != null)
                {
                    _rootElement.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
                }
                
                SyncToolbarButtonState(value);
            }
        }

        public void SetUserVisibility(bool isVisible)
        {
            if (_appBar?.IsSyncing == true)
            {
                return;
            }

            _isUserHidden = !isVisible;
            IsWindowOpen = isVisible && HasActiveManeuverNode();
        }

        private void SyncToolbarButtonState(bool value)
        {
            _appBar?.Sync(value);
        }

        public static ManeuverNodeWindow Create()
        {
            AstrogationLog.Info("Creating ManeuverNodeWindow");

            var options = WindowOptions.Default;
            options.WindowId = "AstrogationManeuverWindow";
            options.IsHidingEnabled = false;
            options.BringToFrontOnPointerDown = false;

            var rootElement = new VisualElement();
            var document = Window.Create(options, rootElement);
            document.sortingOrder = -10;
            var window = document.gameObject.AddComponent<ManeuverNodeWindow>();
            window._rootElement = rootElement;
            window._appBar = new FlightAppBarController(
                "Astrogation",
                ToolbarFlightButtonID,
                window.SetUserVisibility);
            window.BuildUi();
            return window;
        }

        public void Update()
        {
            TryRegisterFlightAppBarButton();

            if (!TryGetFlightContext(out var activeNode))
            {
                _hadActiveManeuverNode = false;
                _currentNodeData = null;
                IsWindowOpen = false;
                return;
            }

            if (!_hadActiveManeuverNode)
            {
                _isUserHidden = false;
            }
            _hadActiveManeuverNode = true;

            _currentNodeData = activeNode;
            _ui.ResolveDirectionMarkerSprites();
            UpdateNodeDataFields(activeNode);
            IsWindowOpen = !_isUserHidden;
            ApplyInitialPositionNextToBurnTimer();
        }

        private bool HasActiveManeuverNode()
        {
            return TryGetFlightContext(out _);
        }

        private void TryRegisterFlightAppBarButton()
        {
            _appBar?.TryRegister(
                DirectionMarkerIconResolver.ResolveSprite(DirectionMarker.ManeuverTarget),
                IsWindowOpen);
        }

        private bool TryGetFlightContext(out ManeuverNodeData activeNode)
        {
            activeNode = null!;

            var gameManager = GameManager.Instance;
            var game = gameManager?.Game;
            var viewController = game?.ViewController;
            var spaceSimulation = game?.SpaceSimulation;
            if (viewController == null || spaceSimulation == null)
            {
                return false;
            }

            var activeVessel = viewController.GetActiveSimVessel();
            if (activeVessel == null)
            {
                return false;
            }

            var maneuverPlan = spaceSimulation.FindSimObject(activeVessel.GlobalId)?.ManeuverPlan;
            if (maneuverPlan == null)
            {
                return false;
            }

            activeNode = maneuverPlan.ActiveNode;
            return activeNode != null;
        }
        
        private void UpdateNodeDataFields(ManeuverNodeData nodeData)
        {
            var vector = nodeData.BurnVector;
            
            // Update field values and set them to not trigger change events
            if (_progradeField != null)
            {
                _progradeField.SetValueWithoutNotify(vector.z.ToString("F2"));
            }
            if (_normalField != null)
            {
                _normalField.SetValueWithoutNotify(vector.y.ToString("F2"));
            }
            if (_radialField != null)
            {
                _radialField.SetValueWithoutNotify(vector.x.ToString("F2"));
            }
            if (_startTimeField != null)
            {
                _startTimeField.SetValueWithoutNotify(ManeuverTimeFormatter.FormatGameTime(nodeData.Time - GetCurrentUniversalTime()));
            }
        }

        private void UpdateNodeBurnVector(Vector3 newBurnVector)
        {
            if (_currentNodeData == null)
            {
                return;
            }

            if (ManeuverNodeEditor.TrySetBurnVector(_currentNodeData, newBurnVector))
            {
                UpdateNodeDataFields(_currentNodeData);
            }
        }

        private void UpdateNodeTime(double newTime)
        {
            if (_currentNodeData == null)
            {
                return;
            }

            if (ManeuverNodeEditor.TrySetTime(_currentNodeData, newTime))
            {
                UpdateNodeDataFields(_currentNodeData);
            }
        }

        private void BuildUi()
        {
            if (_maneuverPanel != null || _rootElement == null)
            {
                return;
            }

            AstrogationLog.Info("Building ManeuverNodeWindow UI");

            _isWindowOpen = false;

            _maneuverPanel = _rootElement;
            _dragController = new ManeuverWindowDragController(_maneuverPanel);

            var controls = _ui.Build(
                _maneuverPanel,
                CurrentNodeVector,
                ManeuverTimeFormatter.FormatGameTime((_currentNodeData?.Time ?? 0) - GetCurrentUniversalTime()),
                () => SetUserVisibility(false),
                SetPrograde,
                SetNormal,
                SetRadial,
                SetStartTime);

            _progradeField = controls.ProgradeField;
            _normalField = controls.NormalField;
            _radialField = controls.RadialField;
            _startTimeField = controls.StartTimeField;
        }

        private void SetPrograde(string newValue)
        {
            if (double.TryParse(newValue, out var value) && _currentNodeData != null)
            {
                var burn = _currentNodeData.BurnVector;
                burn.z = value;
                UpdateNodeBurnVector(burn);
            }
        }

        private void SetNormal(string newValue)
        {
            if (double.TryParse(newValue, out var value) && _currentNodeData != null)
            {
                var burn = _currentNodeData.BurnVector;
                burn.y = value;
                UpdateNodeBurnVector(burn);
            }
        }

        private void SetRadial(string newValue)
        {
            if (double.TryParse(newValue, out var value) && _currentNodeData != null)
            {
                var burn = _currentNodeData.BurnVector;
                burn.x = value;
                UpdateNodeBurnVector(burn);
            }
        }

        private void SetStartTime(string newValue)
        {
            var value = ManeuverTimeFormatter.TryParseGameTime(newValue);
            if (value.HasValue && _currentNodeData != null)
            {
                UpdateNodeTime(GetCurrentUniversalTime() + value.Value);
            }
        }

        private void ApplyInitialPositionNextToBurnTimer()
        {
            if (_hasAppliedInitialPosition || _dragController?.HasUserMovedWindow == true || _maneuverPanel == null)
            {
                return;
            }

            if (BurnTimerAnchor.TryApplyInitialPosition(_maneuverPanel))
            {
                _hasAppliedInitialPosition = true;
            }
        }

        private static double GetCurrentUniversalTime()
        {
            var game = GameManager.Instance?.Game;
            return game?.ViewController?.universalTime
                   ?? game?.SpaceSimulation?.UniverseModel?.UniverseTime
                   ?? 0;
        }

    }
}
