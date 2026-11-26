namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public enum EAITypedRouteFailReason
{
	InvalidRoute,
	InvalidWaypoint,
	EntityInvalid,
	AnchorOutsideWorldGraph,
	NavMeshPathNotFound,
	NavMeshSegmentIncomplete,
	NavMeshStuck,
	JumpLaunchMissed,
	JumpInvalidArguments,
	JumpInterrupted,
	LandingPositionMismatch,
	LandingOutsideWorldGraph
}
