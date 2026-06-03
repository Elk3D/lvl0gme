using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Body
{
    /// <summary>
    /// Automatic step-up for stairs and small lips.
    ///
    /// Algorithm (per movement direction):
    ///   1. Lower ray  — from ankle level forward: detects a blocker (step face).
    ///   2. Upper ray  — from max-step-height forward: checks if the gap is passable.
    ///   3. Drop ray   — from forward + above, casting down: finds the top of the step.
    ///   If lower is blocked, upper is clear, and the rise ≤ maxStepHeight,
    ///   we MovePosition the body upward by the rise amount.
    ///
    /// This runs in FixedUpdate only while grounded so it doesn't fire in the air.
    ///
    /// Attach to: PhysicsBody GameObject.
    /// Requires: Rigidbody on the same object.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class StepHandler : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [SerializeField] private GroundDetector groundDetector;

        private Rigidbody rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            if (!groundDetector.IsGrounded) return;

            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            if (horizontalVel.sqrMagnitude < 0.04f) return; // Only step when moving

            Vector3 primaryDir = horizontalVel.normalized;

            // Check primary direction plus two diagonals for smooth corner navigation.
            TryStep(primaryDir);
            TryStep(Quaternion.Euler(0f,  35f, 0f) * primaryDir);
            TryStep(Quaternion.Euler(0f, -35f, 0f) * primaryDir);
        }

        private void TryStep(Vector3 direction)
        {
            float stepH = settings.maxStepHeight;
            float reach  = settings.stepCheckDistance;

            // ── Lower ray: is there a face blocking our feet? ─────────────────────────
            Vector3 lowerOrigin = transform.position + Vector3.up * 0.04f;
            bool lowerHit = Physics.Raycast(lowerOrigin, direction, out _, reach,
                settings.groundLayerMask, QueryTriggerInteraction.Ignore);

            if (!lowerHit) return; // No obstacle → no step needed.

            // ── Upper ray: is the space above the step height clear? ──────────────────
            Vector3 upperOrigin = transform.position + Vector3.up * (stepH + 0.04f);
            bool upperHit = Physics.Raycast(upperOrigin, direction, reach,
                settings.groundLayerMask, QueryTriggerInteraction.Ignore);

            if (upperHit) return; // Wall is taller than we can step — bail.

            // ── Drop ray: find the top surface of the step ────────────────────────────
            Vector3 dropOrigin = transform.position + direction * reach + Vector3.up * stepH;
            if (!Physics.Raycast(dropOrigin, Vector3.down, out RaycastHit dropHit,
                stepH + 0.1f, settings.groundLayerMask, QueryTriggerInteraction.Ignore))
                return;

            float riseY = dropHit.point.y - transform.position.y;

            // Only step up, never down via this path (falling is handled by gravity).
            if (riseY > 0.005f && riseY <= stepH)
                rb.MovePosition(rb.position + Vector3.up * riseY);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (settings == null || rb == null) return;

            Vector3 vel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            Vector3 dir = vel.sqrMagnitude > 0.01f ? vel.normalized : transform.forward;
            float   h   = settings.maxStepHeight;
            float   r   = settings.stepCheckDistance;

            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(transform.position + Vector3.up * 0.04f, dir * r);

            Gizmos.color = Color.cyan;
            Gizmos.DrawRay(transform.position + Vector3.up * (h + 0.04f), dir * r);

            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawRay(transform.position + dir * r + Vector3.up * h, Vector3.down * (h + 0.1f));
        }
#endif
    }
}
