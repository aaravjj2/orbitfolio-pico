using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.XR;

namespace Orbitfolio
{
    /// <summary>
    /// Reports what the XR runtime actually loaded, instead of assuming a
    /// headset is present. On a PICO device with the PICO Unity Integration
    /// SDK configured in XR Plug-in Management, LoadedDeviceName and the
    /// controller list come from the PICO loader; in the editor or on desktop
    /// this honestly reports that no XR device is active.
    /// </summary>
    public static class PicoRuntimeStatus
    {
        public static bool XrActive => XRSettings.enabled && XRSettings.isDeviceActive;

        public static string Describe()
        {
            if (!XRSettings.enabled)
            {
                return "XR: not enabled in this build (desktop preview)";
            }

            if (!XRSettings.isDeviceActive)
            {
                return "XR: enabled, no device active yet";
            }

            var builder = new StringBuilder();
            builder.Append("XR device: ");
            builder.Append(string.IsNullOrEmpty(XRSettings.loadedDeviceName)
                ? "active"
                : XRSettings.loadedDeviceName);

            var devices = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Controller, devices);
            builder.Append($" · controllers: {devices.Count}");
            return builder.ToString();
        }

        /// <summary>
        /// Casts a selection ray from the right controller when one is
        /// tracked and its trigger is pressed. Returns false on desktop or
        /// when no controller pose is available.
        /// </summary>
        public static bool TryGetControllerRay(out Ray ray)
        {
            ray = default;
            var devices = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right,
                devices);

            foreach (InputDevice device in devices)
            {
                bool triggerPressed =
                    device.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed)
                    && pressed;
                bool hasPose =
                    device.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position)
                    & device.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation);

                if (triggerPressed && hasPose)
                {
                    ray = new Ray(position, rotation * Vector3.forward);
                    return true;
                }
            }

            return false;
        }
    }
}
