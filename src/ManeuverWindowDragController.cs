using UnityEngine;
using UnityEngine.UIElements;

namespace Astrogation
{
    internal sealed class ManeuverWindowDragController
    {
        private readonly VisualElement _panel;
        private bool _isDragging;
        private int _dragPointerId = -1;
        private Vector2 _dragOffset;

        public ManeuverWindowDragController(VisualElement panel)
        {
            _panel = panel;
            _panel.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _panel.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            _panel.RegisterCallback<PointerUpEvent>(OnPointerUp);
            _panel.RegisterCallback<PointerCancelEvent>(OnPointerCancel);
            _panel.RegisterCallback<PointerCaptureOutEvent>(_ => EndDrag());
        }

        public bool HasUserMovedWindow { get; private set; }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (IsDragBlockedTarget(evt.target))
            {
                return;
            }

            _isDragging = true;
            HasUserMovedWindow = true;
            _dragPointerId = evt.pointerId;
            _dragOffset = evt.localPosition;
            _panel.style.left = _panel.worldBound.x;
            _panel.style.top = _panel.worldBound.y;
            _panel.style.right = StyleKeyword.Auto;
            _panel.style.bottom = StyleKeyword.Auto;
            _panel.CapturePointer(evt.pointerId);
            evt.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!_isDragging || evt.pointerId != _dragPointerId)
            {
                return;
            }

            var pointerPosition = (Vector2)evt.position;
            var width = _panel.resolvedStyle.width;
            var height = _panel.resolvedStyle.height;
            var newLeft = Mathf.Clamp(pointerPosition.x - _dragOffset.x, 0, Screen.width - width);
            var newTop = Mathf.Clamp(pointerPosition.y - _dragOffset.y, 0, Screen.height - height);
            _panel.style.left = newLeft;
            _panel.style.top = newTop;
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId == _dragPointerId)
            {
                EndDrag();
                evt.StopPropagation();
            }
        }

        private void OnPointerCancel(PointerCancelEvent evt)
        {
            if (evt.pointerId == _dragPointerId)
            {
                EndDrag();
            }
        }

        private void EndDrag()
        {
            if (_dragPointerId >= 0)
            {
                _panel.ReleasePointer(_dragPointerId);
            }

            _isDragging = false;
            _dragPointerId = -1;
        }

        private static bool IsDragBlockedTarget(object target)
        {
            var element = target as VisualElement;
            for (var i = 0; element != null && i < 5; i++, element = element.parent)
            {
                if (element is TextField or Button)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
