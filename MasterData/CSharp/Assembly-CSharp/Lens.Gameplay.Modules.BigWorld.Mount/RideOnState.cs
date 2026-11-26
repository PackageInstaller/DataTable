using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RideOnState : MountState
{
	private Vector3 saddlePos;

	private bool over;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		if (entity == null || entity2 == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		MountPetProperty mountPetProperty = entity.data.mountProperty as MountPetProperty;
		if (mountPetProperty.mountCfg.defaultMoveType == 2 || mountPetProperty.mountCfg.defaultMoveType == 5 || mountPetProperty.mountCfg.defaultMoveType == 6)
		{
			m_data.controlProperty.SetCanUseGravity(canUseGravity: true);
			m_data.characterControlProperty.EnableGravity(enable: true);
			entity.characterMovement.constrainToGround = true;
		}
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		entity?.AttachSaddle();
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		if (entity == null || entity2 == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.MarkAllManualUpdateSystemsDirty();
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		MountPetProperty mountPetProperty = entity2.data.mountProperty as MountPetProperty;
		m_data.controlProperty.currentMoveType = (ControlProperty.EMoveType)mountPetProperty.mountCfg.defaultMoveType;
		AliveEntity aliveEntity = entity2.data.rider?.GetEntity<AliveEntity>();
		float rideOnAnimationOffset = BattleConfigManager.Data.rideOnAnimationOffset;
		float rideOnAnimationTransitionTime = BattleConfigManager.Data.rideOnAnimationTransitionTime;
		if (mountPetProperty.mountCfg.defaultMoveType == 2)
		{
			m_data.animator.CrossFade("RideOn_F", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			m_data.controlProperty.SetCanUseGravity(canUseGravity: false);
			m_data.characterControlProperty.EnableGravity(enable: false);
			entity2.FlyChangeSet();
			entity.characterMovement.constrainToGround = false;
		}
		else if (mountPetProperty.mountCfg.defaultMoveType == 5)
		{
			m_data.animator.CrossFade("RideOn_G_P", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_G_P", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			m_data.controlProperty.SetCanUseGravity(canUseGravity: false);
			m_data.characterControlProperty.EnableGravity(enable: false);
			entity.characterMovement.constrainToGround = false;
		}
		else if (mountPetProperty.mountCfg.defaultMoveType == 6)
		{
			m_data.animator.CrossFade("RideOn_G_H", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_H", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			m_data.controlProperty.SetCanUseGravity(canUseGravity: false);
			m_data.characterControlProperty.EnableGravity(enable: false);
			entity.characterMovement.constrainToGround = false;
		}
		else
		{
			m_data.animator.CrossFade("RideOn_G", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
		}
		entity2.EnterRide();
		entity2.PlaySolveEffectEx(entity2.data.mountControlConfig.displayTime * BattleConfigManager.Data.rideOnEffectSpeedFactor, entity2.data.mountControlConfig.delayDisplayTime, show: true);
	}
}
