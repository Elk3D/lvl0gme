using LvL0.Player.Input;
using UnityEngine;

namespace LvL0.Player.Movement
{
    /// <summary>
    /// Implements snap (discrete) turning by rotating the XROrigin around the headset position.
    ///
    /// When the right thumbstick is pushed past the threshold, the entire tracking space
    /// pivots by snapAngle degrees around the headset's current world position.
    /// The headset itself stays in the same physical location — only the world rotates
    /// around the player. This matches how BONELAB handles VR rotation.
    ///
    /// Turning is on a cooldown to prevent rapid spinning from a held stick.
    ///
    /// Attach to: any persistent object (PhysicsBody or PlayerController root).
    /// </summary>
    public class SnapTurnController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform xrOrigin;
        [SerializeField] private Transform headsetTransform;
        [SerializeField] private PlayerInputHandler inputHandler;

        [Header("Settings")]
        [Tooltip("Degrees to rotate per snap.")]
        [SerializeField] private float snapAngle = 45f;

        [Tooltip("Thumbstick X magnitude required to trigger a snap.")]
        [SerializeField] private float inputThreshold = 0.65f;

        [Tooltip("Minimum seconds between snaps.")]
        [SerializeField] private float snapCooldown = 0.25f;

        private float _cooldownTimer;
        private bool _wasInDeadzone = true;

        private void Update()
        {
            _cooldownTimer -= Time.deltaTime;

            float turnX = inputHandler.TurnInput.x;
            bool inDeadzone = Mathf.Abs(turnX) < inputThreshold;

            // Snap fires once when the stick crosses the threshold from the deadzone.
            if (!inDeadzone && _wasInDeadzone && _cooldownTimer <= 0f)
            {
                float angle = turnX > 0f ? snapAngle : -snapAngle;
                SnapRotate(angle);
                _cooldownTimer = snapCooldown;
            }

            _wasInDeadzone = inDeadzone;
        }

        private void SnapRotate(float angle)
        {
            if (xrOrigin == null || headsetTransform == null) return;

            // Rotate the XR space around the headset's world Y axis so the
            // player's physical position within the play space is preserved.
            xrOrigin.RotateAround(headsetTransform.position, Vector3.up, angle);
        }

        // Allow runtime reconfiguration.
        public void Configure(Transform origin, Transform headset)
        {
            xrOrigin = origin;
            headsetTransform = headset;
        }
    }
}
