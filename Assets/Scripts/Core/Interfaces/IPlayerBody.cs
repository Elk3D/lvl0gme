using UnityEngine;

namespace LvL0.Core.Interfaces
{
    /// <summary>
    /// Contract for the player's physics body. Locomotion, climbing, and interaction
    /// systems depend on this interface so they are never coupled to the concrete
    /// PhysicsBody implementation.
    /// </summary>
    public interface IPlayerBody
    {
        Rigidbody Rigidbody { get; }
        bool IsGrounded { get; }
        float PlayerHeight { get; }

        /// <summary>World-space position at the bottom of the capsule (floor level).</summary>
        Vector3 FeetPosition { get; }

        /// <summary>Current Rigidbody velocity.</summary>
        Vector3 Velocity { get; }

        void ApplyMovementForce(Vector3 force);
        void Jump(float forceOverride = -1f);
        void SetVelocity(Vector3 velocity);
    }
}
