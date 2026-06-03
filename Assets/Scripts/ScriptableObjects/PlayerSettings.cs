using UnityEngine;

namespace LvL0.ScriptableObjects
{
    /// <summary>
    /// All tunable player parameters in one asset. Drag into any component that needs it.
    /// Create via: Assets > Create > LvL0 > Player Settings
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerSettings", menuName = "LvL0/Player Settings")]
    public class PlayerSettings : ScriptableObject
    {
        // ── Physics ──────────────────────────────────────────────────────────────────
        [Header("Physics")]
        [Tooltip("Player mass in kg. 80 is realistic; heavier = harder to push.")]
        public float mass = 80f;

        [Tooltip("Linear drag applied to the Rigidbody. Provides baseline damping.")]
        public float drag = 4f;

        [Tooltip("Angular drag. Prevents spinning from physics contacts.")]
        public float angularDrag = 10f;

        // ── Movement ─────────────────────────────────────────────────────────────────
        [Header("Movement")]
        public float walkSpeed = 3.0f;
        public float sprintSpeed = 5.5f;

        [Tooltip("Max horizontal speed allowed while airborne.")]
        public float airSpeed = 1.5f;

        [Tooltip("Force per second applied while building toward walk speed on the ground.")]
        public float groundAcceleration = 50f;

        [Tooltip("Force per second applied while building speed in the air.")]
        public float airAcceleration = 15f;

        [Tooltip("Braking force applied when grounded with no movement input.")]
        public float groundBraking = 70f;

        // ── Jump ─────────────────────────────────────────────────────────────────────
        [Header("Jump")]
        [Tooltip("Impulse force applied upward on jump. With 80kg mass, ~480 gives a comfortable hop.")]
        public float jumpForce = 480f;

        [Tooltip("Minimum seconds between jumps.")]
        public float jumpCooldown = 0.25f;

        // ── Capsule ───────────────────────────────────────────────────────────────────
        [Header("Capsule")]
        [Tooltip("Capsule radius in meters. 0.25 fits through standard doorframes.")]
        public float capsuleRadius = 0.25f;

        [Tooltip("Clamp player height to prevent extreme crouch or stand values.")]
        public float minPlayerHeight = 0.6f;
        public float maxPlayerHeight = 2.3f;

        [Tooltip("Starting height before the first headset sample arrives.")]
        public float defaultPlayerHeight = 1.75f;

        [Tooltip("How quickly the capsule height lerps to the measured headset height.")]
        public float capsuleHeightSmoothing = 12f;

        // ── Ground Detection ──────────────────────────────────────────────────────────
        [Header("Ground Detection")]
        [Tooltip("Extra distance below the capsule bottom the sphere is cast.")]
        public float groundCheckDistance = 0.12f;

        [Tooltip("Radius of the ground-detection sphere. Slightly smaller than capsule radius.")]
        public float groundCheckRadius = 0.22f;

        public LayerMask groundLayerMask = ~0; // All layers by default; refine in inspector.

        [Tooltip("Steeper than this angle and the player slides rather than walks.")]
        public float maxSlopeAngle = 46f;

        [Tooltip("Seconds after leaving ground during which jump is still allowed.")]
        public float coyoteTime = 0.12f;

        // ── Steps / Stairs ────────────────────────────────────────────────────────────
        [Header("Steps & Stairs")]
        [Tooltip("Maximum height in meters that can be auto-stepped over.")]
        public float maxStepHeight = 0.35f;

        [Tooltip("How far forward to probe for a step.")]
        public float stepCheckDistance = 0.45f;

        // ── Tracking ──────────────────────────────────────────────────────────────────
        [Header("Tracking")]
        [Tooltip("How fast the physics body is nudged to follow real-world room-scale walking.")]
        public float bodyFollowHeadStrength = 60f;
    }
}
