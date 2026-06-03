using System.Collections.Generic;
using LvL0.Core.Interfaces;
using UnityEngine;
using UnityEngine.XR;

namespace LvL0.Player.Input
{
    /// <summary>
    /// Reads XR controller input using Unity's XR InputDevice API.
    /// This works with any OpenXR-compliant device without requiring an
    /// Input Actions asset, making it portable across headsets.
    ///
    /// Input mapping:
    ///   Left  thumbstick  → movement (forward/back/strafe)
    ///   Right thumbstick  → snap turn
    ///   Left  thumbstick  click  → jump
    ///   Left  grip squeeze > 0.5 → sprint
    ///
    /// JumpInput is a one-shot signal: true only on the frame the button is first pressed.
    ///
    /// Attach to: PhysicsBody (or PlayerController root).
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour, IMovementProvider
    {
        [Header("Settings")]
        [Tooltip("Stick inputs below this magnitude are ignored (eliminates drift).")]
        [SerializeField] private float deadzone = 0.15f;

        [SerializeField] private float sprintGripThreshold = 0.5f;

        private InputDevice leftController;
        private InputDevice rightController;

        private readonly List<InputDevice> deviceBuffer = new List<InputDevice>(4);

        // ── IMovementProvider ─────────────────────────────────────────────────────────

        public Vector2 MovementInput { get; private set; }
        public bool    JumpInput     { get; private set; }
        public bool    SprintInput   { get; private set; }
        public Vector2 TurnInput     { get; private set; }

        // ── Internal state ────────────────────────────────────────────────────────────

        private bool _jumpPreviouslyPressed;

        public bool HasLeftController  => leftController.isValid;
        public bool HasRightController => rightController.isValid;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void OnEnable()
        {
            InputDevices.deviceConnected += OnDeviceConnected;
            FindControllers();
        }

        private void OnDisable()
        {
            InputDevices.deviceConnected -= OnDeviceConnected;
        }

        private void OnDeviceConnected(InputDevice device)
        {
            bool isLeft  = (device.characteristics & (InputDeviceCharacteristics.Left  | InputDeviceCharacteristics.Controller))
                           == (InputDeviceCharacteristics.Left  | InputDeviceCharacteristics.Controller);
            bool isRight = (device.characteristics & (InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller))
                           == (InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller);

            if (isLeft)  leftController  = device;
            if (isRight) rightController = device;
        }

        private void FindControllers()
        {
            deviceBuffer.Clear();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, deviceBuffer);
            if (deviceBuffer.Count > 0) leftController = deviceBuffer[0];

            deviceBuffer.Clear();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, deviceBuffer);
            if (deviceBuffer.Count > 0) rightController = deviceBuffer[0];
        }

        // ── Update ────────────────────────────────────────────────────────────────────

        private void Update()
        {
            // Re-attempt discovery once per frame if controllers are missing.
            if (!leftController.isValid || !rightController.isValid)
                FindControllers();

            ReadMovement();
            ReadJump();
            ReadSprint();
            ReadTurn();
        }

        private void ReadMovement()
        {
            Vector2 raw = Vector2.zero;
            leftController.TryGetFeatureValue(CommonUsages.primary2DAxis, out raw);
            MovementInput = raw.magnitude < deadzone ? Vector2.zero : raw;
        }

        private void ReadJump()
        {
            bool pressed = false;

            // Primary: left thumbstick click
            leftController.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool stickClick);
            pressed = stickClick;

            // Fallback: right primary button (A on Meta / right on Vive)
            if (!pressed)
            {
                rightController.TryGetFeatureValue(CommonUsages.primaryButton, out bool btn);
                pressed = btn;
            }

            JumpInput = pressed && !_jumpPreviouslyPressed;
            _jumpPreviouslyPressed = pressed;
        }

        private void ReadSprint()
        {
            leftController.TryGetFeatureValue(CommonUsages.grip, out float grip);
            SprintInput = grip > sprintGripThreshold;
        }

        private void ReadTurn()
        {
            Vector2 raw = Vector2.zero;
            rightController.TryGetFeatureValue(CommonUsages.primary2DAxis, out raw);
            TurnInput = raw.magnitude < deadzone ? Vector2.zero : raw;
        }
    }
}
