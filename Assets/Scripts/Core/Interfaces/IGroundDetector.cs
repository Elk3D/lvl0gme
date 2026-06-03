using UnityEngine;

namespace LvL0.Core.Interfaces
{
    /// <summary>
    /// Exposes grounded state, slope information, and coyote-time jump eligibility.
    /// Climbing and locomotion systems consume this without knowing the
    /// implementation details of the spherecast.
    /// </summary>
    public interface IGroundDetector
    {
        bool IsGrounded { get; }
        bool IsOnSlope { get; }
        bool IsTooSteep { get; }
        float SlopeAngle { get; }
        Vector3 GroundNormal { get; }
        float DistanceToGround { get; }

        /// <summary>True while grounded OR within coyote-time window after leaving ground.</summary>
        bool CanJump { get; }

        Vector3 ProjectOnSlope(Vector3 moveDirection);
    }
}
