using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class FlightTravelRushState : BaseState
{
	private bool hasLeave;

	private bool hasSet;

	private bool m_useUnityRootMotion;

	private float duration = 5f;

	private bool isTrigger;

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 vector = CalcDesiredVelocity();
		Vector2 normalized = blackBoard.movementInput.normalized;
		if (normalized.sqrMagnitude > 0f)
		{
			if (Vector3.Angle(entity.transform.forward, CameraManager.mainCamera.transform.forward.toXZ()) > 90f)
			{
				normalized.x = 0f - normalized.x;
			}
			if (blackBoard.flyVerticalDir != 0)
			{
				normalized.y = 0f;
			}
			vector += normalized.ToVector3() * BattleConfigManager.Data.flightTravelHorizontalSpeed;
		}
		vector += 3 * blackBoard.flyVerticalDir * Vector3.up;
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
		else
		{
			entity.data.moveProperty.railControl.UpdateTime(blackBoard.deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.flySpeedReviseRatio);
		}
	}

	protected override void EnterDefaultPose()
	{
		isTrigger = false;
		hasLeave = false;
		hasSet = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightLeftRoll, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightBoostSkill, canUse: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		m_useUnityRootMotion = m_entity.GetEntity<AliveEntity>().useUnityRootMotion;
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = false;
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightLeftRoll, canUse: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.FlightBoostSkill, canUse: true);
			hasLeave = true;
		}
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		isTrigger = false;
		m_entity.GetEntity<AliveEntity>().useUnityRootMotion = m_useUnityRootMotion;
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
		OnLeave();
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.canSkillMove)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += entity.GetRootMotionVelocity(blackBoard.skillOffsetTime, blackBoard.deltaTime);
		}
		return zero + blackBoard.skillVelocity;
	}

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector2 normalized = blackBoard.movementInput.normalized;
		if (normalized.sqrMagnitude > 0f)
		{
			if (Vector3.Angle(entity.transform.forward, CameraManager.mainCamera.transform.forward.toXZ()) > 90f)
			{
				normalized.x = 0f - normalized.x;
			}
			if (blackBoard.flyVerticalDir != 0)
			{
				normalized.y = 0f;
			}
			velocity += normalized.ToVector3() * BattleConfigManager.Data.flightTravelHorizontalSpeed;
		}
		velocity += 3 * blackBoard.flyVerticalDir * Vector3.up;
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
		Vector3 position = m_entity.GetEntity<AliveEntity>().LogicPosition + vector;
		if (applyToTransform)
		{
			m_entity.GetEntity<AliveEntity>().transform.position = position;
		}
		return m_entity.GetEntity<AliveEntity>().data.transform.position;
	}
}
