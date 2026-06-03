using LvL0.Player.Body;
using LvL0.Player.Input;
using LvL0.Player.Tracking;
using LvL0.ScriptableObjects;
using UnityEngine;

namespace LvL0.Player.Movement
{
    /// <summary>
    /// Physics-driven locomotion.
    ///
    /// Design principles:
    ///   - All motion is applied as forces to the Rigidbody, never direct velocity writes.
    ///     (The jump is the sole exception: it zeroes Y velocity first for consistency.)
    ///   - Movement direction is relative to the headset's flat forward direction,
    ///     not the body's rotation (body never rotates — XR space handles turning).
    ///   - The force magnitude tapers as the body approaches target speed (proportional
    ///     control), giving smooth acceleration without overshoot.
    ///   - Anti-slide braking is applied when grounded with no input, so the player
    ///     stops quickly on flat ground but slides naturally on slopes.
    ///   - Slope projection keeps velocity flush with the surface to prevent jitter.
    ///
    /// Runs in FixedUpdate so forces are applied at the physics timestep.
    /// Jump detection runs in Update so button presses are not missed between physics ticks.
    ///
    /// Attach to: PhysicsBody GameObject.
    /// </summary>
    public class LocomotionController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private PlayerSettings settings;

        [Header("References")]
        [SerializeField] private PhysicsBody physicsBody;
        [SerializeField] private GroundDetector groundDetector;
        [SerializeField] private PlayerInputHandler inputHandler;
        [SerializeField] private HeadsetTracker headsetTracker;

        private Rigidbody rb;
        private float jumpCooldownTimer;
        private bool jumpQueued;

        // ── Lifecycle ─────────────────────────────────────────────────────────────────

        private void Awake()
        {
            rb = physicsBody.Rigidbody;
        }

        private void Update()
        {
            // Capture jump in Update to avoid missing fast presses between physics frames.
            if (inputHandler.JumpInput && groundDetector.CanJump && jumpCooldownTimer <= 0f)
                jumpQueued = true;

            jumpCooldownTimer -= Time.deltaTime;
        }

        private void FixedUpdate()
        {
            if (jumpQueued)
            {
                physicsBody.Jump();
                jumpCooldownTimer = settings.jumpCooldown;
                jumpQueued = false;
            }

            ApplyMovement();
            ApplyAntiSlide();
            ClampHorizontalSpeed();
        }

        // ── Movement ──────────────────────────────────────────────────────────────────

        private void ApplyMovement()
        {
            Vector2 input = inputHandler.MovementInput;
            if (input.sqrMagnitude < 0.01f) return;

            // Build world-space direction from head facing.
            Vector3 wishDir = headsetTracker.FlatForward * input.y
                            + headsetTracker.FlatRight   * input.x;

            if (wishDir.sqrMagnitude < 0.001f) return;
            wishDir.Normalize();

            bool isGrounded = groundDetector.IsGrounded;

            // Project onto slope surface so movement stays flush with inclines.
            if (isGrounded && groundDetector.IsOnSlope && !groundDetector.IsTooSteep)
                wishDir = groundDetector.ProjectOnSlope(wishDir);

            float targetSpeed = isGrounded
                ? (inputHandler.SprintInput ? settings.sprintSpeed : settings.walkSpeed)
                : settings.airSpeed;

            float accel = isGrounded ? settings.groundAcceleration : settings.airAcceleration;

            // Proportional control: how much speed are we missing in the desired direction?
            Vector3 horizontalVel   = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            float   currentInDir    = Vector3.Dot(horizontalVel, wishDir);
            float   speedDeficit    = targetSpeed - currentInDir;

            if (speedDeficit <= 0f) return; // Already at or above target speed in this direction.

            float forceMag = Mathf.Min(speedDeficit * accel, accel * rb.mass);
            physicsBody.ApplyMovementForce(wishDir * forceMag);

            // Keep body grounded on slopes — counter the tendency to bounce away from angled surfaces.
            if (isGrounded && groundDetector.SlopeAngle > 1f)
                physicsBody.ApplyMovementForce(Vector3.down * rb.mass * 15f);
        }

        private void ApplyAntiSlide()
        {
            // No input + grounded → brake horizontally.
            if (!groundDetector.IsGrounded) return;
            if (inputHandler.MovementInput.sqrMagnitude > 0.01f) return;

            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            if (horizontalVel.sqrMagnitude < 0.001f) return;

            // Calculate the exact force needed to reach zero in this FixedUpdate step
            // then clamp to braking strength so we can't overshoot (which would cause
            // reverse sliding).
            float   maxBrake      = settings.groundBraking * rb.mass;
            float   stopForce     = horizontalVel.magnitude * rb.mass / Time.fixedDeltaTime;
            float   brakeMag      = Mathf.Min(maxBrake, stopForce);
            Vector3 brakeForce    = -horizontalVel.normalized * brakeMag;

            physicsBody.ApplyMovementForce(brakeForce);
        }

        private void ClampHorizontalSpeed()
        {
            float maxSpeed = inputHandler.SprintInput ? settings.sprintSpeed : settings.walkSpeed;
            // In air, allow existing horizontal momentum up to a wider cap.
            if (!groundDetector.IsGrounded)
                maxSpeed = Mathf.Max(maxSpeed, settings.airSpeed * 2.5f);

            Vector3 hVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            if (hVel.magnitude <= maxSpeed) return;

            Vector3 clamped = hVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(clamped.x, rb.linearVelocity.y, clamped.z);
        }
    }
}
