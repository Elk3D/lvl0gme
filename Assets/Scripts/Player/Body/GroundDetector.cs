using LvL0.Core.Interfaces;
using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Body
{
    /// <summary>
    /// Detects ground contact and slope information via a downward SphereCast.
    ///
    /// SphereCast is preferred over a point Raycast because it catches ledge edges
    /// and prevents the body from falling off small geometry lips.
    ///
    /// Coyote time: the CanJump window stays open for a brief period after the player
    /// walks off a ledge, so jumps feel responsive near edges.
    ///
    /// Runs in FixedUpdate (physics timestep) to stay in sync with the Rigidbody.
    ///
    /// Attach to: PhysicsBody GameObject.
    /// </summary>
    public class GroundDetector : MonoBehaviour, IGroundDetector
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [SerializeField] private BodyColliderController bodyCollider;

        // ── IGroundDetector ───────────────────────────────────────────────────────────

        public bool    IsGrounded        { get; private set; }
        public bool    IsOnSlope         { get; private set; }
        public float   SlopeAngle        { get; private set; }
        public Vector3 GroundNormal      { get; private set; } = Vector3.up;
        public float   DistanceToGround  { get; private set; } = float.MaxValue;

        public bool IsTooSteep => SlopeAngle > settings.maxSlopeAngle;
        public bool CanJump    => IsGrounded || _coyoteTimer < settings.coyoteTime;

        // ── Extra state accessible to locomotion ──────────────────────────────────────

        public Collider GroundCollider { get; private set; }
        public bool WasGroundedLastFrame { get; private set; }
        public bool JustLanded    => IsGrounded  && !WasGroundedLastFrame;
        public bool JustLeftGround => !IsGrounded && WasGroundedLastFrame;

        private float _coyoteTimer;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void FixedUpdate()
        {
            WasGroundedLastFrame = IsGrounded;
            PerformGroundCheck();

            if (IsGrounded)
                _coyoteTimer = 0f;
            else
                _coyoteTimer += Time.fixedDeltaTime;
        }

        private void PerformGroundCheck()
        {
            float radius = settings.groundCheckRadius;

            // Cast from just inside the capsule bottom, downward.
            // Starting slightly above the foot pivot avoids self-hits on the capsule edge.
            Vector3 castOrigin = transform.position + Vector3.up * (radius + 0.02f);
            float   castDist   = 0.02f + settings.groundCheckDistance;

            bool hit = Physics.SphereCast(
                castOrigin,
                radius,
                Vector3.down,
                out RaycastHit info,
                castDist,
                settings.groundLayerMask,
                QueryTriggerInteraction.Ignore
            );

            if (hit)
            {
                IsGrounded       = true;
                GroundNormal     = info.normal;
                GroundCollider   = info.collider;
                DistanceToGround = info.distance;
                SlopeAngle       = Vector3.Angle(Vector3.up, info.normal);
                IsOnSlope        = SlopeAngle > 0.5f && SlopeAngle <= settings.maxSlopeAngle;
            }
            else
            {
                IsGrounded       = false;
                GroundNormal     = Vector3.up;
                GroundCollider   = null;
                DistanceToGround = float.MaxValue;
                SlopeAngle       = 0f;
                IsOnSlope        = false;
            }
        }

        // ── IGroundDetector ───────────────────────────────────────────────────────────

        /// <summary>
        /// Reprojects a movement vector onto the slope surface so movement
        /// stays flush with inclines instead of driving the body into the collider.
        /// </summary>
        public Vector3 ProjectOnSlope(Vector3 moveDirection)
        {
            if (!IsOnSlope) return moveDirection;
            float magnitude = moveDirection.magnitude;
            Vector3 projected = Vector3.ProjectOnPlane(moveDirection, GroundNormal);
            return projected.sqrMagnitude > 0.0001f ? projected.normalized * magnitude : projected;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (settings == null) return;
            float r = settings.groundCheckRadius;
            Vector3 origin = transform.position + Vector3.up * (r + 0.02f);

            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(origin, r);
            Gizmos.DrawWireSphere(origin + Vector3.down * (0.02f + settings.groundCheckDistance), r);
            Gizmos.DrawLine(origin, origin + Vector3.down * (0.02f + settings.groundCheckDistance));

            if (IsGrounded)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawRay(transform.position, GroundNormal * 0.5f);
            }
        }
#endif
    }
}
