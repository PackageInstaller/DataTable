using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class MovementControlData
{
	public EMovementDirectionTypeFlags movementDirectionTypeFlags = EMovementDirectionTypeFlags.All;

	public EFsmCharacterVelocityType calculationVelocityType = EFsmCharacterVelocityType.Logic;

	public EFsmRotationModeType rotationModeType = EFsmRotationModeType.OrientToMovement;
}
