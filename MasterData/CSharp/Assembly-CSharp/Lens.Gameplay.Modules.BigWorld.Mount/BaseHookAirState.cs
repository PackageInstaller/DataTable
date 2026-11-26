using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseHookAirState : MountState
{
	private float m_angleOffset = 30f;

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstHookfly);
		RiderCameraTacticsManager.SetFixFollowCameraOffset(p_MountEntity);
	}

	protected override float GetMaxBrakingDeceleration()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return 0f;
		}
		return entity.data.characterControlProperty.brakingDecelerationFlying;
	}

	protected override void HandlePlayerInput_localControlled()
	{
		base.HandlePlayerInput_localControlled();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		blackBoard.movementDirection += blackBoard.flyVerticalDir * entity.transform.up;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		float num = Vector3.Angle(blackBoard.movementDirection, vector);
		if (num > 0f && num < m_angleOffset && blackBoard.flyVerticalDir == 0)
		{
			blackBoard.movementDirection = vector;
		}
		blackBoard.canEnterWater = blackBoard.flyVerticalDir == -1;
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		base.HandlePlayerInput_RemoteControlled();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.inputVector = blackBoard.movementDirection.ToVector2XZ();
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}
}
