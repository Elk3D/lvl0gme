using LvL0.Player.Body;
using LvL0.Player.Input;
using LvL0.Player.Movement;
using LvL0.Player.Tracking;
using UnityEngine;

namespace LvL0.Player
{
    /// <summary>
    /// Root aggregator for the player prefab.
    ///
    /// This component holds serialized references to every subsystem so the
    /// prefab's Inspector is self-documenting and cross-system wiring is visible
    /// in one place. It contains no logic of its own.
    ///
    /// Future milestones will add PhysicsHand references, GrabSystem, ClimbingSystem,
    /// etc. to this class without touching any existing systems.
    ///
    /// Attach to: PhysicsBody GameObject (the root of the player prefab).
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("Body")]
        public PhysicsBody          PhysicsBody;
        public BodyColliderController ColliderController;
        public GroundDetector       GroundDetector;
        public StepHandler          StepHandler;
        public RoomScaleBodyDriver  RoomScaleDriver;

        [Header("Tracking")]
        public HeadsetTracker      HeadsetTracker;
        public ControllerTracker   LeftControllerTracker;
        public ControllerTracker   RightControllerTracker;
        public TrackingSpaceDriver TrackingSpaceDriver;

        [Header("Movement")]
        public LocomotionController LocomotionController;
        public SnapTurnController   SnapTurnController;

        [Header("Input")]
        public PlayerInputHandler InputHandler;

        // ── Future milestone slots (commented out so the struct is clear) ─────────────
        // [Header("Hands — Milestone 2")]
        // public PhysicsHand LeftHand;
        // public PhysicsHand RightHand;

        // [Header("Interaction — Milestone 3")]
        // public GrabSystem   GrabSystem;
        // public ClimbSystem  ClimbSystem;
    }
}
