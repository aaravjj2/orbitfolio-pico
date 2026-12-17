using UnityEngine;

namespace Orbitfolio
{
    /// <summary>
    /// One holding as an orbiting body. Size encodes portfolio weight, the
    /// orbit ring encodes asset class, and color encodes risk or day return
    /// depending on the active mode.
    /// </summary>
    public sealed class OrbitBody : MonoBehaviour
    {
        public Holding Holding { get; private set; }

        private float _orbitRadius;
        private float _angle;
        private float _speed;
        private float _tilt;
        private Renderer _renderer;
        private TextMesh _label;

        public static OrbitBody Create(Holding holding, int index, Transform parent)
        {
            var bodyObject = new GameObject($"Body_{holding.Symbol}");
            bodyObject.transform.SetParent(parent, false);

            float radius = 0.16f + Mathf.Sqrt(Mathf.Max(holding.Weight, 0.001f)) * 0.55f;
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Sphere";
            sphere.transform.SetParent(bodyObject.transform, false);
            sphere.transform.localScale = Vector3.one * (radius * 2f);

            var labelObject = new GameObject("Label");
            labelObject.transform.SetParent(bodyObject.transform, false);
            labelObject.transform.localPosition = new Vector3(0f, radius + 0.22f, 0f);
            var label = labelObject.AddComponent<TextMesh>();
            label.text = holding.Symbol;
            label.fontSize = 64;
            label.characterSize = 0.045f;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = new Color(0.96f, 0.97f, 1f);

            var body = bodyObject.AddComponent<OrbitBody>();
            body.Holding = holding;
            body._orbitRadius = SamplePortfolio.OrbitRadius(holding.AssetClass);
            body._angle = index * 2.399963f; // golden-angle spacing
            body._speed = 0.22f / Mathf.Sqrt(body._orbitRadius);
            body._tilt = (index % 3 - 1) * 0.08f;
            body._renderer = sphere.GetComponent<Renderer>();
            body._label = label;
            body.Place();
            return body;
        }

        public void SetColorMode(ColorMode mode)
        {
            if (_renderer == null || Holding == null)
            {
                return;
            }

            Color color = RiskColorScale.ForHolding(Holding, mode);
            var material = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color"))
            {
                color = color,
            };
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 0.35f);
            }
            _renderer.material = material;
        }

        public void Advance(float deltaTime, bool motionEnabled)
        {
            if (motionEnabled)
            {
                _angle += deltaTime * _speed;
            }
            Place();
            transform.Rotate(Vector3.up, deltaTime * 24f, Space.Self);
        }

        private void LateUpdate()
        {
            // Keep labels readable from wherever the headset is looking.
            Camera mainCamera = Camera.main;
            if (_label != null && mainCamera != null)
            {
                _label.transform.rotation = mainCamera.transform.rotation;
            }
        }

        private void Place()
        {
            transform.localPosition = new Vector3(
                Mathf.Cos(_angle) * _orbitRadius,
                Mathf.Sin(_angle * 2f) * _tilt,
                Mathf.Sin(_angle) * _orbitRadius);
        }
    }
}
