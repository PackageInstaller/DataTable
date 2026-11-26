using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RideOnWState : MountState
{
	private Vector3 saddlePos;

	private float forceUp = 0.98f;

	private int m_playStartEnterRideCallIndex;

	private ControlProperty.EMoveType m_moveType;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 vector = CalcDesiredVelocity();
		if (enableTransition)
		{
			float value = velocityWeightCurve.Evaluate(Mathf.Clamp01(time / transitionDuration));
			value = Mathf.Clamp01(value);
			vector = Vector3.Lerp(blackBoard.lastStateVelocity, vector, value);
		}
		SetVelocity(vector);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		m_data.controlProperty.SetCanUseGravity(canUseGravity: true);
		m_data.characterControlProperty.EnableGravity(enable: true);
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		entity.AttachSaddle();
	}

	public override void OnReset()
	{
		TimerMgr.instance.Stop(m_playStartEnterRideCallIndex);
		m_playStartEnterRideCallIndex = -1;
		base.OnReset();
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
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		MountPetProperty mountPetProperty = entity2.data.mountProperty as MountPetProperty;
		AliveEntity aliveEntity = entity2.data.rider?.GetEntity<AliveEntity>();
		m_moveType = (ControlProperty.EMoveType)mountPetProperty.mountCfg.defaultMoveTypeWater;
		m_data.controlProperty.currentMoveType = m_moveType;
		float rideOnAnimationOffset = BattleConfigManager.Data.rideOnAnimationOffset;
		float rideOnAnimationTransitionTime = BattleConfigManager.Data.rideOnAnimationTransitionTime;
		if (m_moveType == ControlProperty.EMoveType.Air)
		{
			m_data.animator.CrossFade("RideOn_W_A", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_W_A", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			entity2.FlyChangeSet();
		}
		else if (m_moveType == ControlProperty.EMoveType.WaterSurface)
		{
			m_data.animator.CrossFade("RideOn_W_W", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_W_W", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
		}
		else if (m_moveType == ControlProperty.EMoveType.Glide)
		{
			m_data.animator.CrossFade("RideOn_W_P", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_W_P", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
		}
		else if (m_moveType == ControlProperty.EMoveType.HookAir)
		{
			m_data.animator.CrossFade("RideOn_W_H", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
			aliveEntity?.CrossFade("RideOn_W_A_H", rideOnAnimationTransitionTime, -1, rideOnAnimationOffset);
		}
		m_data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_data.characterControlProperty.EnableGravity(enable: false);
		entity.characterMovement.constrainToGround = false;
		entity2.PlaySolveEffectEx(entity2.data.mountControlConfig.displayTime * BattleConfigManager.Data.rideOnEffectSpeedFactor, entity2.data.mountControlConfig.delayDisplayTime, show: true);
		TimerMgr.instance.Stop(m_playStartEnterRideCallIndex);
		m_playStartEnterRideCallIndex = TimerMgr.instance.Once(PlayStartEnterRide, entity2.data.mountControlConfig.delayAttachTime_W);
	}

	private void PlayStartEnterRide(float d)
	{
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && entity.IsValid())
		{
			TimerMgr.instance.Stop(m_playStartEnterRideCallIndex);
			m_playStartEnterRideCallIndex = -1;
			entity.EnterRide();
		}
	}
}
