using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class FlightTravelEvadeState : BaseState
{
	private int dodgeSkillId;

	private bool hasLeave;

	private MyFloat m_currentDodgeTime;

	private MyFloat m_lastDodgeTime = 0;

	private bool m_useUnityRootMotion;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		dodgeSkillId = -1;
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		m_entity.GetEntity<AliveEntity>().data.moveProperty.railControl.UpdateTime(blackBoard.deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.flySpeedReviseRatio);
		Vector3 vector = CalcDesiredVelocity();
		if (vector.sqrMagnitude > 0f)
		{
			vector.z = 0f;
			Vector3 vector2 = entity.data.moveProperty.railOffset + vector * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector2, currentRadius);
		}
		Vector3 currentPosition = entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset);
		m_entity.GetEntity<AliveEntity>().SetWorldPosition(currentPosition);
	}

	public override void OnUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			entity.CrossFadeInFixedTime("FlightTravelMove", 0.25f);
			entity.state.ChangeState(EFsmStateType.FlightTravelMove);
		}
		m_currentDodgeTime += (MyFloat)blackBoard.deltaTime;
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.dodgeRecoverTime > 0)
		{
			MyFloat myFloat = m_entity.GetEntity<AliveEntity>().data.controlProperty.dodgeRecoverTime - blackBoard.deltaTime;
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetDodgeRecoverTime(myFloat);
			if (myFloat <= 0)
			{
				m_entity.GetEntity<AliveEntity>().data.controlProperty.SetDodgeRecoverTime(-1);
				OnLeave();
			}
		}
		AliveData data = m_entity.GetEntity<AliveEntity>().data;
		if (data.IsInWitchTimeArea && m_currentDodgeTime <= (float)BattleConfigManager.Data.dodgeWitchTimeFrame * TimeManager.fixedDeltaTime && m_currentDodgeTime >= m_lastDodgeTime)
		{
			data.SetWitchTimeLeftTime(BattleConfigManager.Data.dodgeWitchTimeDuration + BattleConfigManager.Data.witchTimeAttackExtendTime);
			SkillUtility.DodgeEnterWitchTime(m_entity, blackBoard.evadeRelatedSkillIndex);
			m_lastDodgeTime = m_currentDodgeTime + BattleConfigManager.Data.dodgeWitchTimeGap * 0.001f;
			EntityHandle witchTimeAreaFrom = data.GetWitchTimeAreaFrom();
			if (witchTimeAreaFrom != null)
			{
				m_entity.GetEntity<AliveEntity>().data.SetLockTarget(witchTimeAreaFrom);
			}
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		return zero + blackBoard.skillVelocity;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightLeftRoll, canUse: true);
			hasLeave = true;
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = m_useUnityRootMotion;
		m_entity.GetEntity<AliveEntity>().data.SetWitchTimeLeftTime(-1f);
		if (m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(toStateId).stateType != EFsmStateType.FlightTravelEvade && (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 756 || m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 757 || m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 758 || m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 759))
		{
			using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		}
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
		OnLeave();
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_currentDodgeTime = 0;
		m_lastDodgeTime = 0;
		hasLeave = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightLeftRoll, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_useUnityRootMotion = m_entity.GetEntity<AliveEntity>().useUnityRootMotion;
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = false;
	}

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (velocity.sqrMagnitude > 0f)
		{
			velocity.z = 0f;
			Vector3 vector = entity.data.moveProperty.railOffset + velocity * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector, currentRadius);
		}
		m_entity.GetEntity<AliveEntity>().data.moveProperty.railControl.UpdateTime(blackBoard.deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.flySpeedReviseRatio);
		Vector3 currentPosition = entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset);
		m_entity.GetEntity<AliveEntity>().SetWorldPosition(currentPosition);
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return m_entity.GetEntity<AliveEntity>().LogicPosition;
		}
		return BaseTranslateTransform(velocity, accumulatedVelocity, deltaTime, applyToTransform);
	}

	protected new Vector3 BaseTranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (applyToTransform)
		{
			UpdateRotation();
		}
		Vector3 vector = velocity * deltaTime;
		if (accumulatedVelocity)
		{
			vector += CalcDesiredVelocity() * blackBoard.deltaTime;
		}
		blackBoard.skillDeltaTime += deltaTime;
		Vector3 vector2 = m_entity.GetEntity<AliveEntity>().LogicPosition + vector;
		if (applyToTransform)
		{
			m_entity.GetEntity<AliveEntity>().transform.position = vector2;
		}
		return vector2;
	}
}
