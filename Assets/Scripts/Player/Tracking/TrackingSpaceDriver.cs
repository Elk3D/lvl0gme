using LvL0.Player.Body;
using UnityEngine;

namespace LvL0.Player.Tracking
{
    /// <summary>
    /// The most critical bridge in the VR physics architecture.
    ///
    /// Problem: The XR runtime places the camera/controllers based on real-world sensor data.
    /// The Rigidbody body lives in the physics simulation and can be moved by forces,
    /// collisions, and conveyor belts independently of the player's physical movement.
    ///
    /// Solution: Each LateUpdate, we slide the XROrigin so the headset camera appears
    /// to be sitting exactly above the physics body's feet. The player's real-world head
    /// movement offsets from the XROrigin, so the camera stays naturally at their eye level.
    ///
    /// Analogy: the XROrigin is a "stage" we push around the world under the player,
    /// keeping the headset viewport aligned with where the physics body is.
    ///
    /// Attach to: any persistent GameObject (e.g. the PhysicsBody or a PlayerController root).
    /// </summary>
    public class TrackingSpaceDriver : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Root of the XR rig (XROrigin GameObject).")]
        [SerializeField] private Transform xrOrigin;

        [Tooltip("Main Camera transform inside the XR rig (tracks the HMD).")]
        [SerializeField] private Transform headsetTransform;

        [Tooltip("The physics body GameObject. Its position.y is treated as the floor (capsule bottom).")]
        [SerializeField] private BodyColliderController bodyCollider;

        [Header("Debug")]
        [SerializeField] private bool showDebugGizmos = true;

        // Cached world-space target for gizmos
        private Vector3 debugTargetOrigin;

        private void LateUpdate()
        {
            if (xrOrigin == null || headsetTransform == null || bodyCollider == null)
                return;

            AlignTrackingSpaceToBody();
        }

        private void AlignTrackingSpaceToBody()
        {
            // The headset's offset from the XROrigin in world space (XZ only).
            // This is how far the player has physically walked inside their room.
            float headOffsetX = headsetTransform.position.x - xrOrigin.position.x;
            float headOffsetZ = headsetTransform.position.z - xrOrigin.position.z;

            // The physics body pivot sits at the capsule BOTTOM (feet level).
            Vector3 feetWorld = bodyCollider.transform.position;

            // Slide XROrigin so the headset XZ matches the body XZ.
            // Keep XROrigin Y at feet level — the camera's real-world height above the
            // tracking floor naturally provides the correct eye height.
            Vector3 targetOrigin = new Vector3(
                feetWorld.x - headOffsetX,
                feetWorld.y,
                feetWorld.z - headOffsetZ
            );

            xrOrigin.position = targetOrigin;
            debugTargetOrigin = targetOrigin;
        }

        // ── Public API ────────────────────────────────────────────────────────────────

        public void Configure(Transform origin, Transform headset, BodyColliderController body)
        {
            xrOrigin = origin;
            headsetTransform = headset;
            bodyCollider = body;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!showDebugGizmos) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(debugTargetOrigin, 0.05f);
            if (headsetTransform != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(debugTargetOrigin, headsetTransform.position);
            }
        }
#endif
    }
}
