using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using static System.String;

namespace Astrogation
{
    internal sealed class ManeuverNodeWindowUi
    {
        private const int WindowWidth = 364;
        private const int ValueFieldWidth = 132;
        private const int StepFieldWidth = 56;

        private readonly List<DirectionMarkerVisual> _directionMarkerVisuals = new();
        private readonly Dictionary<DirectionMarker, Sprite> _directionMarkerSprites = new();
        private bool _directionMarkersResolved;

        public ManeuverNodeWindowControls Build(
            VisualElement root,
            Vector3 currentNodeVector,
            string startTimeText,
            System.Action close,
            System.Action<string> onProgradeChanged,
            System.Action<string> onNormalChanged,
            System.Action<string> onRadialChanged,
            System.Action<string> onStartTimeChanged)
        {
            ConfigureRoot(root);
            root.Add(CreateColumnHeaderRow());

            var progradeField = CreateLabeledInputRow(
                root,
                "Prograde (m/s)",
                DirectionMarker.Retrograde,
                DirectionMarker.Prograde,
                Format(CultureInfo.InvariantCulture, "{0:F2}", currentNodeVector.z),
                new Color(0.0f, 1.0f, 0.4f),
                1.0,
                onProgradeChanged);

            var normalField = CreateLabeledInputRow(
                root,
                "Normal (m/s)",
                DirectionMarker.AntiNormal,
                DirectionMarker.Normal,
                Format(CultureInfo.InvariantCulture, "{0:F2}", currentNodeVector.y),
                new Color(1.0f, 0.3f, 0.6f),
                1.0,
                onNormalChanged);

            var radialField = CreateLabeledInputRow(
                root,
                "Radial (m/s)",
                DirectionMarker.AntiRadial,
                DirectionMarker.Radial,
                Format(CultureInfo.InvariantCulture, "{0:F2}", currentNodeVector.x),
                new Color(0.2f, 0.6f, 1.0f),
                1.0,
                onRadialChanged);

            var startTimeField = CreateLabeledInputRow(
                root,
                "Start Time (UT)",
                DirectionMarker.TimeMinus,
                DirectionMarker.TimePlus,
                startTimeText,
                new Color(0.8f, 0.8f, 0.2f),
                1.0,
                onStartTimeChanged,
                ManeuverTimeFormatter.TryParseGameTime,
                ManeuverTimeFormatter.FormatGameTime,
                ManeuverTimeFormatter.TryParseGameTimeStep,
                "1s",
                value => System.Math.Max(0, value));

            var closeButton = CreateCloseButton(close);
            root.Add(closeButton);
            closeButton.BringToFront();

            return new ManeuverNodeWindowControls(
                progradeField,
                normalField,
                radialField,
                startTimeField);
        }

        public void ResolveDirectionMarkerSprites()
        {
            if (_directionMarkersResolved)
            {
                foreach (var sprite in _directionMarkerSprites.Values)
                {
                    if (sprite == null)
                    {
                        _directionMarkersResolved = false;
                        break;
                    }
                }

                if (_directionMarkersResolved)
                {
                    return;
                }

                _directionMarkerSprites.Clear();
            }

            _directionMarkersResolved = true;
            foreach (var markerVisual in _directionMarkerVisuals)
            {
                if (!ApplyDirectionMarkerSprite(markerVisual))
                {
                    _directionMarkersResolved = false;
                }
            }
        }

        public static void SetFieldValue(TextField field, string value)
        {
            if (field.value != value)
            {
                field.SetValueWithoutNotify(value);
                SetFieldValidation(field, true);
            }
        }

        private static void ConfigureRoot(VisualElement root)
        {
            root.name = "AstrogationManeuverRoot";
            root.pickingMode = PickingMode.Position;
            root.style.position = Position.Absolute;
            root.style.width = WindowWidth;
            root.style.height = 142;
            root.style.display = DisplayStyle.None;
            root.style.bottom = 140;
            root.style.right = 280;
            root.style.backgroundColor = new Color(0.0f, 0.004f, 0.018f, 0.96f);
            root.style.borderTopColor = new Color(0.16f, 0.17f, 0.42f, 1.0f);
            root.style.borderRightColor = new Color(0.16f, 0.17f, 0.42f, 1.0f);
            root.style.borderBottomColor = new Color(0.16f, 0.17f, 0.42f, 1.0f);
            root.style.borderLeftColor = new Color(0.16f, 0.17f, 0.42f, 1.0f);
            root.style.borderTopWidth = 1;
            root.style.borderRightWidth = 1;
            root.style.borderBottomWidth = 1;
            root.style.borderLeftWidth = 1;
            root.style.borderTopLeftRadius = 8;
            root.style.borderTopRightRadius = 8;
            root.style.borderBottomLeftRadius = 8;
            root.style.borderBottomRightRadius = 8;
            root.style.paddingTop = 8;
            root.style.paddingBottom = 8;
            root.style.paddingLeft = 5;
            root.style.paddingRight = 5;
        }

        private static Button CreateCloseButton(System.Action close)
        {
            return new Button(close)
            {
                text = "x",
                style =
                {
                    position = Position.Absolute,
                    left = 1.5f,
                    top = 0.5f,
                    width = 16,
                    minWidth = 16,
                    height = 16,
                    minHeight = 16,
                    paddingLeft = 0,
                    paddingRight = 0,
                    paddingTop = 0,
                    paddingBottom = 0,
                    fontSize = 8,
                },
            };
        }

        private TextField CreateLabeledInputRow(
            VisualElement parent,
            string label,
            DirectionMarker negativeDirectionMarker,
            DirectionMarker positiveDirectionMarker,
            string defaultValue,
            Color labelColor,
            double defaultStep,
            System.Action<string> onValueChanged,
            System.Func<string, double?>? parseValue = null,
            System.Func<double, string>? formatValue = null,
            System.Func<string, double?>? parseStep = null,
            string? defaultStepText = null,
            System.Func<double, double>? normalizeResult = null)
        {
            parseValue ??= ManeuverTimeFormatter.TryParseBurnComponent;
            formatValue ??= value => Format(CultureInfo.InvariantCulture, "{0:F2}", value);
            parseStep ??= ManeuverTimeFormatter.TryParsePositiveNumber;
            defaultStepText ??= ManeuverTimeFormatter.FormatStepValue(defaultStep);

            var container = new VisualElement
            {
                name = label,
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    marginTop = 2,
                    marginBottom = 2,
                },
            };

            var textField = new TextField
            {
                value = defaultValue,
                isDelayed = true,
                style =
                {
                    color = labelColor,
                    fontSize = 11,
                    width = ValueFieldWidth,
                    minWidth = ValueFieldWidth,
                    height = 27,
                    minHeight = 27,
                    marginLeft = 2,
                    marginRight = 2,
                    paddingLeft = 4,
                    paddingRight = 4,
                    paddingTop = 1,
                    paddingBottom = 3,
                    unityTextAlign = TextAnchor.MiddleRight,
                },
            };

            textField.RegisterValueChangedCallback(evt =>
            {
                var isValid = parseValue(evt.newValue).HasValue;
                SetFieldValidation(textField, isValid);
                if (isValid)
                {
                    onValueChanged(evt.newValue);
                }
            });
            AlignTextFieldTextRight(textField);

            var stepField = new TextField
            {
                value = defaultStepText,
                style =
                {
                    fontSize = 10,
                    width = StepFieldWidth,
                    minWidth = StepFieldWidth,
                    height = 27,
                    minHeight = 27,
                    marginLeft = 0,
                    paddingLeft = 4,
                    paddingRight = 4,
                    paddingTop = 1,
                    paddingBottom = 3,
                    unityTextAlign = TextAnchor.MiddleRight,
                },
            };
            AlignTextFieldTextRight(stepField);
            stepField.RegisterValueChangedCallback(evt => SetFieldValidation(stepField, parseStep(evt.newValue).HasValue));

            double GetStep()
            {
                return parseStep(stepField.value) ?? defaultStep;
            }

            var leftButtonsContainer = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            leftButtonsContainer.Add(CreateIncrementButton("<<", () => ApplyStep(-10)));
            leftButtonsContainer.Add(CreateIncrementButton("<", () => ApplyStep(-1)));

            var rightButtonsContainer = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            rightButtonsContainer.Add(CreateIncrementButton(">", () => ApplyStep(1)));
            rightButtonsContainer.Add(CreateIncrementButton(">>", () => ApplyStep(10)));

            container.Add(CreateDirectionMarker(negativeDirectionMarker, labelColor));
            container.Add(leftButtonsContainer);
            container.Add(textField);
            container.Add(rightButtonsContainer);
            container.Add(CreateDirectionMarker(positiveDirectionMarker, labelColor, 2, 0));
            container.Add(stepField);
            parent.Add(container);

            return textField;

            void ApplyStep(double multiplier)
            {
                var val = parseValue(textField.value);
                if (val.HasValue)
                {
                    var step = GetStep();
                    var result = val.Value + step * multiplier;
                    if (!ManeuverTimeFormatter.IsFinite(result))
                    {
                        return;
                    }

                    result = normalizeResult?.Invoke(result) ?? result;
                    if (parseValue(result.ToString("R", CultureInfo.InvariantCulture)).HasValue)
                    {
                        var newValue = formatValue(result);
                        textField.SetValueWithoutNotify(newValue);
                        onValueChanged(newValue);
                    }
                }
            }
        }

        private static void AlignTextFieldTextRight(TextField field)
        {
            field.RegisterCallback<AttachToPanelEvent>(_ => ApplyTextFieldTextAlignment(field));
            ApplyTextFieldTextAlignment(field);
        }

        private static void ApplyTextFieldTextAlignment(TextField field)
        {
            field.Query<VisualElement>().ForEach(element =>
            {
                if (element.ClassListContains(TextField.inputUssClassName) ||
                    element.ClassListContains("unity-base-text-field__input"))
                {
                    element.style.unityTextAlign = TextAnchor.MiddleRight;
                }
            });
        }

        private VisualElement CreateDirectionMarker(DirectionMarker marker, Color color, int marginLeft = 2, int marginRight = 2)
        {
            var container = new VisualElement
            {
                style =
                {
                    width = 24,
                    minWidth = 24,
                    height = 24,
                    marginLeft = marginLeft,
                    marginRight = marginRight,
                    alignItems = Align.Center,
                    justifyContent = Justify.Center,
                },
            };

            var icon = new UnityEngine.UIElements.Image
            {
                tintColor = color,
                style =
                {
                    width = 18,
                    height = 18,
                    display = DisplayStyle.None,
                },
            };
            if (marker == DirectionMarker.TimeMinus)
            {
                icon.style.scale = new Vector2(-1, 1);
            }
            else if (marker == DirectionMarker.Normal)
            {
                icon.style.marginTop = 2;
            }

            container.Add(icon);
            _directionMarkerVisuals.Add(new DirectionMarkerVisual(marker, icon));
            ApplyDirectionMarkerSprite(_directionMarkerVisuals[^1]);

            return container;
        }

        private bool ApplyDirectionMarkerSprite(DirectionMarkerVisual markerVisual)
        {
            var sprite = GetDirectionMarkerSprite(markerVisual.Marker);
            if (sprite == null)
            {
                markerVisual.Icon.style.display = DisplayStyle.None;
                return false;
            }

            markerVisual.Icon.sprite = sprite;
            markerVisual.Icon.style.display = DisplayStyle.Flex;
            return true;
        }

        private Sprite? GetDirectionMarkerSprite(DirectionMarker marker)
        {
            if (_directionMarkerSprites.TryGetValue(marker, out var cachedSprite) && cachedSprite != null)
            {
                return cachedSprite;
            }

            var sprite = DirectionMarkerIconResolver.ResolveSprite(marker);
            if (sprite != null)
            {
                _directionMarkerSprites[marker] = sprite;
            }

            return sprite;
        }

        private static VisualElement CreateColumnHeaderRow()
        {
            var container = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    marginBottom = 4,
                },
            };

            container.Add(CreateColumnHeaderLabel("-", 24, 2, 2));
            container.Add(CreateColumnHeaderLabel("x10", 24, 1, 1));
            container.Add(CreateColumnHeaderLabel("x1", 24, 1, 1));
            container.Add(CreateColumnHeaderLabel("VECTOR", ValueFieldWidth, 3, 3));
            container.Add(CreateColumnHeaderLabel("x1", 24, 1, 1));
            container.Add(CreateColumnHeaderLabel("x10", 24, 1, 1));
            container.Add(CreateColumnHeaderLabel("+", 24, 2, 0));
            container.Add(CreateColumnHeaderLabel("INCREMENT", StepFieldWidth, 0, 0));

            return container;
        }

        private static Label CreateColumnHeaderLabel(string text, int width, int marginLeft, int marginRight)
        {
            return new Label(text)
            {
                style =
                {
                    color = new Color(0.0f, 1.0f, 0.8f),
                    fontSize = 8,
                    width = width,
                    minWidth = width,
                    marginLeft = marginLeft,
                    marginRight = marginRight,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    unityTextAlign = TextAnchor.MiddleCenter,
                },
            };
        }

        private static void SetFieldValidation(TextField field, bool isValid)
        {
            var color = isValid
                ? new Color(0.25f, 0.45f, 0.75f, 0.0f)
                : new Color(1.0f, 0.15f, 0.15f, 1.0f);

            field.style.borderTopColor = color;
            field.style.borderRightColor = color;
            field.style.borderBottomColor = color;
            field.style.borderLeftColor = color;
            field.style.borderTopWidth = isValid ? 0 : 1;
            field.style.borderRightWidth = isValid ? 0 : 1;
            field.style.borderBottomWidth = isValid ? 0 : 1;
            field.style.borderLeftWidth = isValid ? 0 : 1;
        }

        private static Button CreateIncrementButton(string label, System.Action onClick)
        {
            return new Button(onClick)
            {
                text = label,
                style =
                {
                    width = 24,
                    minWidth = 24,
                    height = 20,
                    marginLeft = 1,
                    marginRight = 1,
                    paddingLeft = 0,
                    paddingRight = 0,
                    paddingTop = 0,
                    paddingBottom = 0,
                    fontSize = 9,
                },
            };
        }

        private sealed class DirectionMarkerVisual
        {
            public DirectionMarkerVisual(DirectionMarker marker, UnityEngine.UIElements.Image icon)
            {
                Marker = marker;
                Icon = icon;
            }

            public DirectionMarker Marker { get; }
            public UnityEngine.UIElements.Image Icon { get; }
        }
    }
}
