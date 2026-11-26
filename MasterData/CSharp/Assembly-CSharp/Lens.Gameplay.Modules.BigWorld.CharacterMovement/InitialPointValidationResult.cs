using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public struct InitialPointValidationResult
{
	public Vector3 originalPosition;

	public Vector3 validPosition;

	public string reason;

	public EUnstuckMode resolvedBy;

	public bool positionChanged => validPosition != originalPosition;
}
