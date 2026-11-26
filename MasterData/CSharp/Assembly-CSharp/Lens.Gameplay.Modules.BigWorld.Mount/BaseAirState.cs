using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseAirState : MountState
{
	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		entity?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstFly);
		RiderCameraTacticsManager.SetFixFollowCameraOffset(p_MountEntity);
		entity?.data.controlProperty.SetCanUseGravity(canUseGravity: false);
	}

	public override void Leave(long toStateId)
	{
		p_MountEntity.GetEntity<MountEntity>()?.data.controlProperty.SetCanUseGravity(canUseGravity: true);
		base.Leave(toStateId);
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
		if (blackBoard.movementDirection.sqrMagnitude > 0.01f && entity is MountEntity mountEntity && mountEntity.data.rider?.entity is HeroEntity heroEntity)
		{
			KiboCatchProperty.KiboCatchStatus kiboCatchStatus = heroEntity.data.kiboCatchProperty.GetKiboCatchStatus();
			if (kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.NoAim && kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.Shoot)
			{
				blackBoard.movementDirection = blackBoard.movementDirection.toXZ().normalized * blackBoard.movementDirection.magnitude;
			}
		}
		blackBoard.movementDirection += blackBoard.flyVerticalDir * entity.transform.up;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		float num = Vector3.Angle(blackBoard.movementDirection, vector);
		float num2 = ((blackBoard.movementDirection.y >= 0f) ? BattleConfigManager.Data.airMountMoveDeadZoneUpAngle : BattleConfigManager.Data.airMountMoveDeadZoneDownAngle);
		if (num > 0f && num < num2 && blackBoard.flyVerticalDir == 0)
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
