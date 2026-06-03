using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace LvL0.Player.Tracking
{
    public enum ControllerHand { Left, Right }

    /// <summary>
    /// Tracks a single XR controller's world-space pose and velocity.
    ///
    /// Attach to: Left Hand Anchor or Right Hand Anchor inside the XR rig.
    /// Set controllerAnchor to the same GameObject (or its Transform).
    ///
    /// Physics hands (Milestone 2) will read WorldPosition and WorldVelocity from
    /// this component to drive ConfigurableJoint targets without needing to re-query
    /// the XR device each frame.
    /// </summary>
    public class ControllerTracker : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private ControllerHand hand;

        [Tooltip("The Transform that the XR runtime moves to match the physical controller.")]
        [SerializeField] private Transform controllerAnchor;

        private InputDevice device;
        private readonly List<InputDevice> deviceBuffer = new List<InputDevice>(4);

        private Vector3 previousWorldPosition;

        // ── Public API ────────────────────────────────────────────────────────────────

        public ControllerHand Hand => hand;
        public Transform Anchor    => controllerAnchor;

        public Vector3    WorldPosition        => controllerAnchor != null ? controllerAnchor.position : Vector3.zero;
        public Quaternion WorldRotation        => controllerAnchor != null ? controllerAnchor.rotation : Quaternion.identity;

        /// <summary>
        /// Hardware velocity when available; falls back to frame-delta approximation.
        /// Physics hands add this to the thrown object's initial velocity.
        /// </summary>
        public Vector3 WorldVelocity        { get; private set; }
        public Vector3 WorldAngularVelocity { get; private set; }

        public bool IsTracking => controllerAnchor != null;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            InputDevices.deviceConnected += OnDeviceConnected;
            TryFindDevice();
        }

        private void OnDisable()
        {
            InputDevices.deviceConnected -= OnDeviceConnected;
        }

        private void OnDeviceConnected(InputDevice connectedDevice)
        {
            if (MatchesHand(connectedDevice))
                device = connectedDevice;
        }

        private void Update()
        {
            if (!device.isValid)
            {
                TryFindDevice();
                WorldVelocity = Time.deltaTime > 0f
                    ? (WorldPosition - previousWorldPosition) / Time.deltaTime
                    : Vector3.zero;
                WorldAngularVelocity = Vector3.zero;
            }
            else
            {
                if (!device.TryGetFeatureValue(CommonUsages.deviceVelocity, out Vector3 vel))
                    vel = Time.deltaTime > 0f ? (WorldPosition - previousWorldPosition) / Time.deltaTime : Vector3.zero;
                WorldVelocity = vel;

                device.TryGetFeatureValue(CommonUsages.deviceAngularVelocity, out Vector3 angVel);
                WorldAngularVelocity = angVel;
            }

            previousWorldPosition = WorldPosition;
        }

        // ── Internals ─────────────────────────────────────────────────────────────────

        private void TryFindDevice()
        {
            deviceBuffer.Clear();
            var characteristics = hand == ControllerHand.Left
                ? InputDeviceCharacteristics.Left  | InputDeviceCharacteristics.Controller
                : InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller;
            InputDevices.GetDevicesWithCharacteristics(characteristics, deviceBuffer);
            if (deviceBuffer.Count > 0)
                device = deviceBuffer[0];
        }

        private bool MatchesHand(InputDevice d)
        {
            var required = hand == ControllerHand.Left
                ? InputDeviceCharacteristics.Left  | InputDeviceCharacteristics.Controller
                : InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller;
            return (d.characteristics & required) == required;
        }
    }
}
