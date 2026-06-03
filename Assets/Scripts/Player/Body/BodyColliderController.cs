using LvL0.Player.Tracking;
using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Body
{
    /// <summary>
    /// Dynamically resizes the CapsuleCollider to match the player's real-world height.
    ///
    /// The headset's local Y position relative to the XROrigin is the real height of
    /// the player's eyes above the tracking floor. We treat that as the capsule height
    /// (clamped to sane extremes). This gives automatic crouching: duck in real life →
    /// capsule shrinks → player can physically fit through low gaps.
    ///
    /// Capsule pivot is at the BOTTOM (feet). The center.y is offset to half-height so
    /// the geometry grows upward from the pivot.
    ///
    /// Attach to: PhysicsBody GameObject (same as PhysicsBody).
    /// </summary>
    [RequireComponent(typeof(CapsuleCollider))]
    public class BodyColliderController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [Tooltip("HeadsetTracker exposes LocalPosition.y — the real-world eye height.")]
        [SerializeField] private HeadsetTracker headsetTracker;

        private CapsuleCollider capsule;
        private float targetHeight;

        // ── Public API ────────────────────────────────────────────────────────────────

        public float CurrentHeight { get; private set; }
        public float HalfHeight    => CurrentHeight * 0.5f;
        public float Radius        => settings.capsuleRadius;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void Awake()
        {
            capsule = GetComponent<CapsuleCollider>();
            CurrentHeight = settings.defaultPlayerHeight;
            targetHeight  = settings.defaultPlayerHeight;
            CommitCapsule(CurrentHeight);
        }

        private void Update()
        {
            UpdateTargetHeight();
            CurrentHeight = Mathf.Lerp(CurrentHeight, targetHeight,
                Time.deltaTime * settings.capsuleHeightSmoothing);
            CommitCapsule(CurrentHeight);
        }

        private void UpdateTargetHeight()
        {
            if (headsetTracker == null || !headsetTracker.IsTracking)
            {
                targetHeight = settings.defaultPlayerHeight;
                return;
            }

            // LocalPosition.y is the eye height above the XROrigin floor.
            float eyeHeight = headsetTracker.LocalPosition.y;
            targetHeight = Mathf.Clamp(eyeHeight, settings.minPlayerHeight, settings.maxPlayerHeight);
        }

        private void CommitCapsule(float height)
        {
            capsule.height = height;
            capsule.radius = settings.capsuleRadius;
            // Growing upward from pivot: center is at half-height above the pivot.
            capsule.center = new Vector3(0f, height * 0.5f, 0f);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (settings == null) return;
            Gizmos.color = new Color(0f, 1f, 0f, 0.35f);
            // Bottom sphere
            Gizmos.DrawWireSphere(transform.position + Vector3.up * settings.capsuleRadius, settings.capsuleRadius);
            // Top sphere
            float h = CurrentHeight > 0 ? CurrentHeight : settings.defaultPlayerHeight;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * (h - settings.capsuleRadius), settings.capsuleRadius);
        }
#endif
    }
}
