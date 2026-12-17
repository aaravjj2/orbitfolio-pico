using System.Collections.Generic;
using UnityEngine;

namespace Orbitfolio
{
    /// <summary>
    /// Builds the whole Orbitfolio scene procedurally at startup, so the
    /// project runs from an empty scene: portfolio core, one orbit ring per
    /// asset class, a labeled body per holding, lighting, a desktop camera
    /// fallback, and selection by mouse click or XR controller trigger.
    /// On a PICO headset the XR camera rig from the PICO SDK takes over
    /// tracking; this bootstrap only adds a camera when the scene has none.
    /// </summary>
    public sealed class OrbitfolioBootstrap : MonoBehaviour
    {
        public ColorMode Mode { get; private set; } = ColorMode.Risk;
        public bool MotionEnabled { get; private set; } = true;
        public Holding Selected { get; private set; }

        private readonly List<OrbitBody> _bodies = new List<OrbitBody>();
        private Transform _core;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (FindObjectOfType<OrbitfolioBootstrap>() == null)
            {
                new GameObject("Orbitfolio").AddComponent<OrbitfolioBootstrap>();
            }
        }

        private void Awake()
        {
            EnsureCameraAndLight();
            BuildCore();
            BuildOrbitRings();
            BuildBodies();
            Select(SamplePortfolio.Holdings[0]);
            gameObject.AddComponent<PortfolioHud>().Bind(this);
        }

        private void Update()
        {
            float delta = Mathf.Min(Time.deltaTime, 0.05f);
            if (_core != null)
            {
                _core.Rotate(Vector3.up, delta * 10f, Space.Self);
            }
            foreach (OrbitBody body in _bodies)
            {
                body.Advance(delta, MotionEnabled);
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                SetMode(ColorMode.Risk);
            }
            if (Input.GetKeyDown(KeyCode.T))
            {
                SetMode(ColorMode.Return);
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                ToggleMotion();
            }

            if (Input.GetMouseButtonDown(0) && Camera.main != null)
            {
                TrySelect(Camera.main.ScreenPointToRay(Input.mousePosition));
            }
            if (PicoRuntimeStatus.TryGetControllerRay(out Ray controllerRay))
            {
                TrySelect(controllerRay);
            }
        }

        public void SetMode(ColorMode mode)
        {
            Mode = mode;
            foreach (OrbitBody body in _bodies)
            {
                body.SetColorMode(mode);
            }
        }

        public void ToggleMotion()
        {
            MotionEnabled = !MotionEnabled;
        }

        public void Select(Holding holding)
        {
            Selected = holding;
        }

        private void TrySelect(Ray ray)
        {
            if (Physics.Raycast(ray, out RaycastHit hit, 60f))
            {
                OrbitBody body = hit.collider.GetComponentInParent<OrbitBody>();
                if (body != null)
                {
                    Select(body.Holding);
                }
            }
        }

        private void EnsureCameraAndLight()
        {
            RenderSettings.ambientLight = new Color(0.45f, 0.5f, 0.65f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.02f, 0.03f, 0.09f);
            RenderSettings.fogDensity = 0.012f;

            if (Camera.main == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                Camera camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.02f, 0.03f, 0.09f);
                cameraObject.transform.position = new Vector3(0f, 3.4f, -9.5f);
                cameraObject.transform.LookAt(new Vector3(0f, 0.4f, 0f));
                cameraObject.AddComponent<AudioListener>();
            }

            var lightObject = new GameObject("Core Light");
            lightObject.transform.position = new Vector3(0f, 1.2f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.9f, 0.64f);
            light.intensity = 2.2f;
            light.range = 30f;
        }

        private void BuildCore()
        {
            var core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            core.name = "PortfolioCore";
            core.transform.SetParent(transform, false);
            core.transform.localScale = Vector3.one * 1.1f;
            var material = new Material(Shader.Find("Standard") ?? Shader.Find("Unlit/Color"))
            {
                color = new Color(1f, 0.78f, 0.35f),
            };
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(0.55f, 0.32f, 0f));
            }
            core.GetComponent<Renderer>().material = material;
            _core = core.transform;
        }

        private void BuildOrbitRings()
        {
            foreach (KeyValuePair<string, float> orbit in SamplePortfolio.Orbits)
            {
                var ringObject = new GameObject($"Orbit_{orbit.Key}");
                ringObject.transform.SetParent(transform, false);
                LineRenderer line = ringObject.AddComponent<LineRenderer>();
                const int segments = 128;
                line.positionCount = segments + 1;
                line.useWorldSpace = false;
                line.widthMultiplier = 0.012f;
                line.material = new Material(Shader.Find("Unlit/Color"))
                {
                    color = new Color(0.19f, 0.35f, 0.62f, 0.8f),
                };
                for (int i = 0; i <= segments; i++)
                {
                    float angle = i / (float)segments * Mathf.PI * 2f;
                    line.SetPosition(i, new Vector3(
                        Mathf.Cos(angle) * orbit.Value,
                        0f,
                        Mathf.Sin(angle) * orbit.Value));
                }
            }
        }

        private void BuildBodies()
        {
            IReadOnlyList<Holding> holdings = SamplePortfolio.Holdings;
            for (int i = 0; i < holdings.Count; i++)
            {
                OrbitBody body = OrbitBody.Create(holdings[i], i, transform);
                body.SetColorMode(Mode);
                _bodies.Add(body);
            }
        }
    }
}
