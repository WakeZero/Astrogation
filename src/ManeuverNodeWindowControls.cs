using UnityEngine.UIElements;

namespace Astrogation
{
    internal sealed class ManeuverNodeWindowControls
    {
        public ManeuverNodeWindowControls(
            TextField progradeField,
            TextField normalField,
            TextField radialField,
            TextField startTimeField)
        {
            ProgradeField = progradeField;
            NormalField = normalField;
            RadialField = radialField;
            StartTimeField = startTimeField;
        }

        public TextField ProgradeField { get; }
        public TextField NormalField { get; }
        public TextField RadialField { get; }
        public TextField StartTimeField { get; }
    }
}
