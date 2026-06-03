using UnityEngine;

namespace LvL0.Utilities
{
    /// <summary>
    /// Shared physics math. Any system that needs these calculations imports from here
    /// rather than duplicating logic.
    /// </summary>
    public static class PhysicsUtils
    {
        /// <summary>Horizontal speed of a Rigidbody (Y ignored).</summary>
        public static float HorizontalSpeed(Rigidbody rb)
        {
            return new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
        }

        /// <summary>
        /// Compute the force required to reach targetVelocity from currentVelocity
        /// in exactly one physics step, clamped to maxForce.
        /// </summary>
        public static Vector3 VelocityMatchForce(Vector3 targetVelocity, Vector3 currentVelocity,
            float mass, float maxForce)
        {
            Vector3 delta = targetVelocity - currentVelocity;
            Vector3 force = delta * (mass / Time.fixedDeltaTime);
            return force.magnitude > maxForce ? force.normalized * maxForce : force;
        }

        /// <summary>Returns true if the given surface normal allows walking.</summary>
        public static bool IsSlopeWalkable(Vector3 normal, float maxAngleDegrees)
        {
            return Vector3.Angle(Vector3.up, normal) <= maxAngleDegrees;
        }

        /// <summary>Downward SphereCast convenience wrapper.</summary>
        public static bool GroundSphereCast(Vector3 origin, float radius, float distance,
            LayerMask layerMask, out RaycastHit hit)
        {
            return Physics.SphereCast(origin, radius, Vector3.down, out hit, distance,
                layerMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>
        /// Strip the Y component from a vector and optionally normalize it.
        /// </summary>
        public static Vector3 FlatDirection(Vector3 v, bool normalize = true)
        {
            Vector3 flat = new Vector3(v.x, 0f, v.z);
            return normalize && flat.sqrMagnitude > 0.0001f ? flat.normalized : flat;
        }

        /// <summary>
        /// Returns the world-space velocity of a point on a Rigidbody body,
        /// accounting for angular velocity. Needed for throw calculations on
        /// physics hands in Milestone 2.
        /// </summary>
        public static Vector3 PointVelocity(Rigidbody rb, Vector3 worldPoint)
        {
            return rb.linearVelocity + Vector3.Cross(rb.angularVelocity, worldPoint - rb.worldCenterOfMass);
        }
    }
}
