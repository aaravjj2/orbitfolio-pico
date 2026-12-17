using UnityEngine;

namespace Orbitfolio
{
    /// <summary>
    /// Minimal heads-up panel: project title, XR runtime status, color-mode
    /// and motion controls, and the selected holding. IMGUI keeps the first
    /// prototype dependency-free; a world-space canvas anchored in front of
    /// the user is the planned replacement for headset use.
    /// </summary>
    public sealed class PortfolioHud : MonoBehaviour
    {
        private OrbitfolioBootstrap _bootstrap;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;

        public void Bind(OrbitfolioBootstrap bootstrap)
        {
            _bootstrap = bootstrap;
        }

        private void OnGUI()
        {
            if (_bootstrap == null)
            {
                return;
            }

            EnsureStyles();
            const float width = 360f;
            GUILayout.BeginArea(new Rect(16f, 16f, width, 340f), GUI.skin.box);
            GUILayout.Label("Orbitfolio", _titleStyle);
            GUILayout.Label(
                "Holdings as orbiting bodies: size is weight, orbit is asset " +
                "class, color is risk or day return. Sample data only.",
                _bodyStyle);
            GUILayout.Label(PicoRuntimeStatus.Describe(), _bodyStyle);
            GUILayout.Space(8f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_bootstrap.Mode == ColorMode.Risk
                    ? "Color: risk ✓"
                    : "Color: risk"))
            {
                _bootstrap.SetMode(ColorMode.Risk);
            }
            if (GUILayout.Button(_bootstrap.Mode == ColorMode.Return
                    ? "Color: return ✓"
                    : "Color: return"))
            {
                _bootstrap.SetMode(ColorMode.Return);
            }
            if (GUILayout.Button(_bootstrap.MotionEnabled ? "Pause" : "Resume"))
            {
                _bootstrap.ToggleMotion();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.Label("Selected holding", _titleStyle);
            GUILayout.Label(
                _bootstrap.Selected != null
                    ? _bootstrap.Selected.Describe()
                    : "Click a body, or point and pull the trigger.",
                _bodyStyle);
            GUILayout.Label(
                "Keys: R risk · T return · Space pause. " +
                "Not investment advice.",
                _bodyStyle);
            GUILayout.EndArea();
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                wordWrap = true,
            };
        }
    }
}
