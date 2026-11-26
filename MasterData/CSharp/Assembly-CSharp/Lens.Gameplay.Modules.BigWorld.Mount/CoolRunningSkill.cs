using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Common;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CoolRunningSkill : BaseState
{
	private Transform m_hips;

	private Vector3 m_defaultPos;

	private AnimationCurve m_heightCurve;

	private AnimationCurve m_skillIKCurve;

	private float m_delayLeaveTime;

	private bool m_playedEnd;

	private EntityHandle rider;

	private FullBodyBipedIK m_fullBodyBipedIK;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		rider = m_entity.GetEntity<MountEntity>()?.data.rider;
		m_fullBodyBipedIK = rider?.GetEntity<AliveEntity>()?.model.Get<FullBodyBipedIK>();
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
		entity.data.moveProperty.railControl.UpdateTime(blackBoard.deltaTime, entity.data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
		if (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			if (!m_playedEnd)
			{
				entity.CrossFadeInFixedTime("CoolRunningMove", 0.25f);
				m_playedEnd = true;
			}
			m_delayLeaveTime -= blackBoard.deltaTime;
			if (m_delayLeaveTime <= 0f)
			{
				entity.state.ChangeState(EFsmStateType.CoolRunningMove);
			}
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

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 zero = Vector3.zero;
		if (m_heightCurve != null)
		{
			float num = (float)Mathf.Max(m_data.skillSyncInfo.curFrame, 0) / (float)m_data.skillSyncInfo.frameCount;
			float num2 = (float)Mathf.Max(m_data.skillSyncInfo.curFrame - 1, 0) / (float)m_data.skillSyncInfo.frameCount;
			zero.y = m_heightCurve.Evaluate(num) - m_heightCurve.Evaluate(num2);
		}
		return zero / blackBoard.deltaTime;
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
		}
		else if (m_heightCurve != null)
		{
			Vector3 velocity = CalcDesiredVelocity();
			entity.characterMovement.velocity = velocity;
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
		else
		{
			base.Move(addVelocity);
		}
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
		if (m_heightCurve != null)
		{
			entity.data.RemoveFreshBonesCallBack(OnFreshBonesCallBack);
			m_hips = null;
			m_heightCurve = null;
			entity.characterMovement.constrainToGround = true;
		}
		if (m_skillIKCurve != null && m_fullBodyBipedIK != null)
		{
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, 0f, 0f);
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, 0f, 0f);
			m_fullBodyBipedIK.solver.IKPositionWeight = 0f;
		}
		if (!entity.data.isMainControl && !m_playedEnd)
		{
			entity.CrossFadeInFixedTime("CoolRunningMove", 0.25f);
			m_playedEnd = true;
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
		m_heightCurve = null;
		m_skillIKCurve = null;
		rider = null;
		m_fullBodyBipedIK = null;
	}

	protected override void EnterDefaultPose()
	{
		m_delayLeaveTime = 0f;
		m_playedEnd = false;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		MountControlConfig mountControlConfig = (entity as MountEntity)?.data.mountControlConfig;
		if (mountControlConfig != null && mountControlConfig.useSkillHeightCurve)
		{
			m_heightCurve = mountControlConfig.skillHeightCurve;
			m_hips = entity.model.GetTransform("Hips");
			m_defaultPos = m_hips.localPosition;
			entity.characterMovement.constrainToGround = false;
			m_delayLeaveTime = 0.25f;
			entity.data.AddFreshBonesCallBack(OnFreshBonesCallBack);
		}
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		if (mountControlConfig != null && mountControlConfig.useSKillIKCurve && m_fullBodyBipedIK != null)
		{
			m_skillIKCurve = mountControlConfig.skillIKCurve;
			AliveEntity entity2 = rider.GetEntity<AliveEntity>();
			m_fullBodyBipedIK.solver.leftHandEffector.target.position = m_fullBodyBipedIK.solver.leftHandEffector.bone.position + entity2.transform.forward * 0.25f + entity2.transform.up * -0.2f;
			m_fullBodyBipedIK.solver.rightHandEffector.target.position = m_fullBodyBipedIK.solver.rightHandEffector.bone.position + entity2.transform.forward * 0.25f + entity2.transform.up * -0.2f;
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, 1f, 0f);
			m_fullBodyBipedIK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, 1f, 0f);
		}
	}

	private void OnFreshBonesCallBack()
	{
		m_hips.localPosition = m_defaultPos;
	}

	protected override void UpdateRotation()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Quaternion currentRotation = entity.data.moveProperty.railControl.GetCurrentRotation();
		currentRotation = Quaternion.LookRotation((currentRotation * Vector3.forward).toXZ());
		entity.transform.rotation = Quaternion.Slerp(entity.transform.rotation, currentRotation, blackBoard.deltaTime * entity.data.characterControlProperty.flyRotationRate * 2f);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.canSkillMove)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if (blackBoard.deltaTime > 0f)
		{
			Vector3 vector = zero;
			vector.z = 0f;
			Vector3 vector2 = entity.data.moveProperty.railOffset + vector * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector2, currentRadius);
			zero += entity.data.moveProperty.railControl.GetRailVelocity(blackBoard.deltaTime, entity.data.aliveProperty.SpeedReviseRatio, entity.data.moveProperty.railOffset);
		}
		zero += blackBoard.skillVelocity;
		return entity.characterMovement.ConstrainVectorToPlane(zero);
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
		if (!accumulatedVelocity)
		{
			m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		}
		else
		{
			if (deltaTime > 0f)
			{
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				Vector3 vector2 = vector;
				vector2.z = 0f;
				Vector3 vector3 = entity.data.moveProperty.railOffset + vector2 * blackBoard.deltaTime;
				float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
				entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector3, currentRadius);
				vector = entity.data.moveProperty.railControl.GetRailVelocity(blackBoard.deltaTime, entity.data.aliveProperty.SpeedReviseRatio, entity.data.moveProperty.railOffset);
			}
			m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		}
		blackBoard.skillDeltaTime += deltaTime;
		Vector3 vector4 = m_entity.GetEntity<AliveEntity>().LogicPosition + vector * deltaTime;
		if (applyToTransform)
		{
			m_entity.GetEntity<AliveEntity>().transform.position = vector4;
		}
		return vector4;
	}
}
