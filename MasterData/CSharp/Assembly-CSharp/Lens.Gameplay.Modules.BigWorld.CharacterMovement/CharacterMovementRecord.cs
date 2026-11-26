using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class CharacterMovementRecord
{
	public static bool OpenCharacterMovementDebug;

	public static void DebugPosition(string tag, Transform transform, Vector3 position, Collider collider = null)
	{
		_ = OpenCharacterMovementDebug;
	}

	public static void DebugPositionV(string tag, Transform transform, Vector3 velocity)
	{
		_ = OpenCharacterMovementDebug;
	}

	public static void DebugPosition(string tag, Transform transform, LayerMask mask)
	{
		_ = OpenCharacterMovementDebug;
	}

	public static void DebugRestrictMove(string tag, Transform transform, RestrictMoveConstraint restrictMoveConstraint)
	{
		_ = OpenCharacterMovementDebug;
	}
}
