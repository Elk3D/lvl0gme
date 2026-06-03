using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace LvL0.Player.Tracking
{
    /// <summary>
    /// Reads headset world-space position and rotation from the XR subsystem.
    ///
    /// Attach to: XROrigin (or any persistent GameObject in the scene).
    /// The headsetTransform field should reference the Main Camera inside the XR rig.
    ///
    /// FlatForward and FlatRight project the headset facing onto the horizontal plane —
    /// this is what LocomotionController uses so looking up/down doesn't affect movement direction.
    /// </summary>
    public class HeadsetTracker : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Root of the XR rig (XROrigin).")]
        [SerializeField] private Transform xrOrigin;

        [Tooltip("The Main Camera Transform inside the XR rig (tracks HMD).")]
        [SerializeField] private Transform headsetTransform;

        private InputDevice hmdDevice;
        private readonly List<InputDevice> deviceBuffer = new List<InputDevice>(4);

        // ── Public API ────────────────────────────────────────────────────────────────

        public bool IsTracking => headsetTransform != null;

        public Vector3 WorldPosition   => headsetTransform != null ? headsetTransform.position  : Vector3.zero;
        public Quaternion WorldRotation => headsetTransform != null ? headsetTransform.rotation : Quaternion.identity;

        /// <summary>
        /// Headset position relative to the XROrigin root.
        /// Y component equals the player's real-world height above the tracking floor.
        /// </summary>
        public Vector3 LocalPosition
        {
            get
            {
                if (headsetTransform == null || xrOrigin == null) return Vector3.zero;
                return xrOrigin.InverseTransformPoint(headsetTransform.position);
            }
        }

        /// <summary>Headset forward direction with Y zeroed and renormalized.</summary>
        public Vector3 FlatForward
        {
            get
            {
                if (headsetTransform == null) return Vector3.forward;
                Vector3 f = headsetTransform.forward;
                f.y = 0f;
                return f.sqrMagnitude > 0.001f ? f.normalized : Vector3.forward;
            }
        }

        /// <summary>Headset right direction with Y zeroed and renormalized.</summary>
        public Vector3 FlatRight
        {
            get
            {
                if (headsetTransform == null) return Vector3.right;
                Vector3 r = headsetTransform.right;
                r.y = 0f;
                return r.sqrMagnitude > 0.001f ? r.normalized : Vector3.right;
            }
        }

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            InputDevices.deviceConnected += OnDeviceConnected;
            TryFindHMD();
        }

        private void OnDisable()
        {
            InputDevices.deviceConnected -= OnDeviceConnected;
        }

        private void OnDeviceConnected(InputDevice device)
        {
            if ((device.characteristics & InputDeviceCharacteristics.HeadMounted) != 0)
                hmdDevice = device;
        }

        private void TryFindHMD()
        {
            deviceBuffer.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeadMounted, deviceBuffer);
            if (deviceBuffer.Count > 0)
                hmdDevice = deviceBuffer[0];
        }

        // ── Editor Helpers ────────────────────────────────────────────────────────────

        /// <summary>Called by TrackingSpaceDriver or editor tooling to inject references.</summary>
        public void Configure(Transform origin, Transform headset)
        {
            xrOrigin = origin;
            headsetTransform = headset;
        }
    }
}
