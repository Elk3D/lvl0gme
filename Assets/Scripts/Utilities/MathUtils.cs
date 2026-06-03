using UnityEngine;

namespace LvL0.Utilities
{
    /// <summary>
    /// General math helpers used across multiple systems.
    /// </summary>
    public static class MathUtils
    {
        /// <summary>Maps a value from one range to another, clamped.</summary>
        public static float RemapClamped(float value, float fromMin, float fromMax,
            float toMin, float toMax)
        {
            return Mathf.Lerp(toMin, toMax, Mathf.InverseLerp(fromMin, fromMax, value));
        }

        /// <summary>Returns a copy of v with Y set to zero.</summary>
        public static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>Returns a copy of v with Y replaced.</summary>
        public static Vector3 WithY(Vector3 v, float y) => new Vector3(v.x, y, v.z);

        /// <summary>
        /// Critically-damped spring force toward a target.
        /// stiffness ≈ ω², damping ≈ 2ω for critical damping (ω = natural frequency).
        /// Use for physics hands driving toward controller targets in Milestone 2.
        /// </summary>
        public static float SpringForce(float current, float target, float velocity,
            float stiffness, float damping)
        {
            return (target - current) * stiffness - velocity * damping;
        }

        /// <summary>Vector3 overload of SpringForce (per-axis).</summary>
        public static Vector3 SpringForce(Vector3 current, Vector3 target, Vector3 velocity,
            float stiffness, float damping)
        {
            return (target - current) * stiffness - velocity * damping;
        }

        /// <summary>
        /// Smooth exponential decay — framerate-independent alternative to Lerp.
        /// halfLife is the time in seconds for the gap to halve.
        /// </summary>
        public static float ExponentialDecay(float current, float target, float halfLife, float dt)
        {
            return target + (current - target) * Mathf.Pow(0.5f, dt / halfLife);
        }

        public static Vector3 ExponentialDecay(Vector3 current, Vector3 target, float halfLife, float dt)
        {
            float k = Mathf.Pow(0.5f, dt / halfLife);
            return target + (current - target) * k;
        }
    }
}
