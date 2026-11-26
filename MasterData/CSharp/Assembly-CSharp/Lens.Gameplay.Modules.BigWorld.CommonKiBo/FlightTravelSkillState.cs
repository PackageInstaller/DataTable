using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class FlightTravelSkillState : BaseState
{
	private Transform m_hips;

	private Vector3 m_defaultPos;

	private AnimationCurve m_skillIKCurve;

	private EntityHandle rider;

	private FullBodyBipedIK m_fullBodyBipedIK;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		if (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			entity.CrossFadeInFixedTime("FlightTravelMove", 0.25f);
			entity.state.ChangeState(EFsmStateType.FlightTravelMove);
		}
		if (m_skillIKCurve != null && m_fullBodyBipedIK != null)
		{
			if (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None)
			{
				m_fullBodyBipedIK.solver.IKPositionWeight = 0f;
				return;
			}
			float num = (float)Mathf.Max(m_data.skillSyncInfo.curFrame, 0) / (float)m_data.skillSyncInfo.frameCount;
			m_fullBodyBipedIK.solver.IKPositionWeight = m_skillIKCurve.Evaluate(num);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 vector = CalcDesiredVelocity();
		if (vector.sqrMagnitude > 0f)
		{
			vector.z = 0f;
			Vector3 vector2 = entity.data.moveProperty.railOffset + vector * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector2, currentRadius);
		}
		else
		{
			entity.data.moveProperty.railOffset = Vector3.Slerp(entity.data.moveProperty.railOffset, Vector3.zero, blackBoard.deltaTime);
		}
		Vector3 currentPosition = entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset);
		m_entity.GetEntity<AliveEntity>().SetWorldPosition(currentPosition);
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

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
			return;
		}
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
		if (m_data.skillSyncInfo.skillState != ESkillStateType.None && m_data.skillSyncInfo.curSkillSlot != 102 && m_data.skillSyncInfo.curSkillSlot != 101)
		{
			using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		}
		if (m_skillIKCurve != null && m_fullBodyBipedIK != null)
		{
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, 0f, 0f);
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, 0f, 0f);
			m_fullBodyBipedIK.solver.IKPositionWeight = 0f;
		}
		if (!entity.data.isMainControl)
		{
			entity.CrossFadeInFixedTime("FlightTravelMove", 0.25f);
		}
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_skillIKCurve != null && m_fullBodyBipedIK != null)
		{
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, 0f, 0f);
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, 0f, 0f);
			m_fullBodyBipedIK.solver.IKPositionWeight = 0f;
		}
		m_hips = null;
		m_skillIKCurve = null;
		rider = null;
		m_fullBodyBipedIK = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		_ = (entity as MountEntity)?.data.mountControlConfig;
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
	}

	private void OnFreshBonesCallBack()
	{
		m_hips.localPosition = m_defaultPos;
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
		if (velocity.sqrMagnitude > 0f)
		{
			velocity.z = 0f;
			Vector3 vector = entity.data.moveProperty.railOffset + velocity * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector, currentRadius);
		}
		else
		{
			entity.data.moveProperty.railOffset = Vector3.Slerp(entity.data.moveProperty.railOffset, Vector3.zero, blackBoard.deltaTime);
		}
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
