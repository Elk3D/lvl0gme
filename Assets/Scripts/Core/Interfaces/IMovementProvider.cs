using UnityEngine;

namespace LvL0.Core.Interfaces
{
    /// <summary>
    /// Abstracts input source from movement logic.
    /// Swap in a replay provider or an AI provider without touching LocomotionController.
    /// </summary>
    public interface IMovementProvider
    {
        /// <summary>Normalized [-1,1] movement axes from thumbstick.</summary>
        Vector2 MovementInput { get; }

        /// <summary>True on the frame a jump is requested (one-shot, not held).</summary>
        bool JumpInput { get; }

        bool SprintInput { get; }

        /// <summary>Right thumbstick X for turning.</summary>
        Vector2 TurnInput { get; }
    }
}
