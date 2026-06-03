using LvL0.Player.Tracking;
using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Body
{
    /// <summary>
    /// Handles room-scale walking: when the player physically moves within their
    /// play space, the headset's local XZ offset changes. This driver applies a
    /// corresponding MovePosition delta to the physics body so the capsule
    /// follows without teleporting or breaking physics contacts.
    ///
    /// This is distinct from thumbstick locomotion: it handles physical head movement
    /// only, keeping the play-space and body in agreement.
    ///
    /// Attach to: PhysicsBody GameObject.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class RoomScaleBodyDriver : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [SerializeField] private HeadsetTracker headsetTracker;
        [SerializeField] private Transform xrOrigin;

        private Rigidbody rb;
        private Vector3 previousHeadLocalXZ;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            previousHeadLocalXZ = GetHeadLocalXZ();
        }

        private void FixedUpdate()
        {
            if (headsetTracker == null || !headsetTracker.IsTracking) return;

            Vector3 currentHeadLocalXZ = GetHeadLocalXZ();
            Vector3 delta = currentHeadLocalXZ - previousHeadLocalXZ;

            // Only process if the player actually moved in room space.
            if (delta.sqrMagnitude > 0.000001f)
            {
                // Transform the local XZ delta into world space using the XROrigin rotation.
                Vector3 worldDelta = xrOrigin != null
                    ? xrOrigin.TransformDirection(delta)
                    : delta;

                rb.MovePosition(rb.position + worldDelta);
            }

            previousHeadLocalXZ = currentHeadLocalXZ;
        }

        private Vector3 GetHeadLocalXZ()
        {
            Vector3 local = headsetTracker.LocalPosition;
            return new Vector3(local.x, 0f, local.z);
        }
    }
}
