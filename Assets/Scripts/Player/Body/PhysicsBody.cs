using LvL0.Core.Interfaces;
using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Body
{
    /// <summary>
    /// The player's authoritative physical presence.
    ///
    /// Rigidbody pivot is at the BOTTOM of the capsule (feet level).
    /// CapsuleCollider grows upward from this pivot so that crouching
    /// shortens the capsule from the top without the feet sinking through the floor.
    ///
    /// Attach to: PhysicsBody GameObject.
    /// Required components: Rigidbody, CapsuleCollider.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class PhysicsBody : MonoBehaviour, IPlayerBody
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [SerializeField] private GroundDetector groundDetector;
        [SerializeField] private BodyColliderController colliderController;

        private Rigidbody rb;

        // ── IPlayerBody ───────────────────────────────────────────────────────────────

        public Rigidbody Rigidbody   => rb;
        public bool      IsGrounded  => groundDetector != null && groundDetector.IsGrounded;
        public float     PlayerHeight => colliderController != null
                                           ? colliderController.CurrentHeight
                                           : settings.defaultPlayerHeight;

        /// <summary>
        /// World-space feet position. Because the Rigidbody pivot is at the capsule bottom,
        /// this is simply transform.position.
        /// </summary>
        public Vector3 FeetPosition => transform.position;
        public Vector3 Velocity     => rb.linearVelocity;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            ApplySettings();
        }

        private void ApplySettings()
        {
            rb.mass            = settings.mass;
            rb.linearDamping   = settings.drag;
            rb.angularDamping  = settings.angularDrag;
            rb.interpolation   = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            // Freeze all rotation — the capsule must never tip over.
            // Turning is done by rotating the XR tracking space, not the body.
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }

        // ── IPlayerBody methods ───────────────────────────────────────────────────────

        public void ApplyMovementForce(Vector3 force)
        {
            rb.AddForce(force, ForceMode.Force);
        }

        /// <summary>
        /// Applies an upward impulse. Cancels existing vertical velocity first for
        /// consistent jump height regardless of what the body was doing.
        /// forceOverride ≤ 0 → uses PlayerSettings.jumpForce.
        /// </summary>
        public void Jump(float forceOverride = -1f)
        {
            float force = forceOverride > 0f ? forceOverride : settings.jumpForce;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * force, ForceMode.Impulse);
        }

        public void SetVelocity(Vector3 velocity)
        {
            rb.linearVelocity = velocity;
        }

        /// <summary>
        /// Sets only the XZ velocity components. Used by locomotion to cancel
        /// slide without touching vertical (gravity) velocity.
        /// </summary>
        public void SetHorizontalVelocity(float x, float z)
        {
            rb.linearVelocity = new Vector3(x, rb.linearVelocity.y, z);
        }

        /// <summary>
        /// Moves body by a delta using MovePosition (physics-safe teleport within one frame).
        /// Used by room-scale walking integration and step handler.
        /// </summary>
        public void MoveByDelta(Vector3 delta)
        {
            rb.MovePosition(rb.position + delta);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (rb != null) ApplySettings();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, 0.05f); // pivot/feet dot
        }
#endif
    }
}
