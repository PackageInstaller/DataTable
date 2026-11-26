using Azur.Gameplay.Log;
using Lens.Framework;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class SkillState : MountState
{
	private Transform m_hips;

	private Vector3 m_defaultPos;

	private AnimationCurve m_heightCurve;

	private AnimationCurve m_skillIKCurve;

	private float m_delayLeaveTime;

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
		if (m_data.skillSyncInfo.curFrame >= m_data.skillSyncInfo.frameCount || m_data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			bool flag = entity.state.GetBool(entity.state.globalData.Flying);
			bool flag2 = entity.state.GetBool(entity.state.globalData.HookFly);
			bool flag3 = entity.state.GetBool(entity.state.globalData.Glide);
			bool flag4 = entity.state.GetBool(entity.state.globalData.Swim);
			string stateName;
			if (flag)
			{
				stateName = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? "FlyMove" : "FlyIdle");
			}
			else if (flag2)
			{
				stateName = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? "FlyMove_H" : "FlyIdle_H");
			}
			else if (flag3)
			{
				stateName = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? "FlyMove_P" : "FlyIdle_P");
			}
			else if (flag4)
			{
				stateName = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? "Run_Mount_W" : "Idle_Mount_W");
			}
			else
			{
				stateName = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? "Run_Mount" : "Idle_Mount");
			}
			if (!entity.data.skillProperty.playedEnd)
			{
				entity.CrossFadeInFixedTime(stateName, 0.25f);
				entity.data.skillProperty.SetPlayedEnd(playedEnd: true);
			}
			m_delayLeaveTime -= blackBoard.deltaTime;
			if (m_delayLeaveTime <= 0f)
			{
				EFsmStateType stateType;
				if (flag)
				{
					stateType = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? EFsmStateType.Fly : EFsmStateType.FlyIdle);
				}
				else if (flag2)
				{
					stateType = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? EFsmStateType.HookFly : EFsmStateType.HookFlyIdle);
				}
				else if (flag3)
				{
					stateType = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? EFsmStateType.GlideMove : EFsmStateType.GlideIdle);
				}
				else if (flag4)
				{
					stateType = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? EFsmStateType.RunWater : EFsmStateType.IdleWater);
				}
				else
				{
					stateType = ((m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.magnitude > 0f) ? EFsmStateType.Run : EFsmStateType.Idle);
				}
				entity.state.ChangeState(stateType);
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
		entity.data.controlProperty.SetCanMove(canMove: true);
		entity.data.controlProperty.SetCanRotate(canRotate: true);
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
		bool flag = entity.state.GetBool(entity.state.globalData.Flying);
		bool flag2 = entity.state.GetBool(entity.state.globalData.HookFly);
		if (!entity.data.isMainControl)
		{
			string stateName;
			if (flag)
			{
				stateName = "FlyIdle";
			}
			else
			{
				stateName = ((!flag2) ? "Idle_Mount" : "FlyIdle_H");
			}
			if (!entity.data.skillProperty.playedEnd)
			{
				entity.CrossFadeInFixedTime(stateName, 0.25f);
				entity.data.skillProperty.SetPlayedEnd(playedEnd: true);
			}
		}
		if (flag)
		{
			entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
		}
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.skillProperty.SetPlayedEnd(playedEnd: false);
		MountControlConfig mountControlConfig = (entity as MountEntity)?.data.mountControlConfig;
		if (mountControlConfig != null && mountControlConfig.useSkillHeightCurve)
		{
			m_heightCurve = mountControlConfig.skillHeightCurve;
			m_hips = entity.model.GetTransform("Hips");
			m_defaultPos = m_hips.localPosition;
			m_delayLeaveTime = 0.25f;
			entity.characterMovement.PauseGroundConstraint(0.3f);
			entity.data.AddFreshBonesCallBack(OnFreshBonesCallBack);
		}
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
		bool flag = entity.state.GetBool(entity.state.globalData.Flying);
		bool flag2 = entity.state.GetBool(entity.state.globalData.HookFly);
		if (flag | flag2)
		{
			entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		}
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

	public override void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime = 0f)
	{
		if (m_data.controlProperty.canSkillMove)
		{
			SkillTranslate(velocity, accumulatedVelocity, deltaTime);
		}
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		if (!m_data.controlProperty.canSkillMove)
		{
			return m_entity.entity.data.transform.position;
		}
		return BaseTranslateTransform(velocity, accumulatedVelocity, deltaTime, applyToTransform);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.canSkillMove)
		{
			return Vector3.zero;
		}
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += entity.transform.rotation * Quaternion.Inverse(blackBoard.rootRot) * entity.GetRootMotionVelocity(blackBoard.skillOffsetTime, blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += entity.data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += entity.data.transform.forward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		zero += blackBoard.skillVelocity;
		entity.rootMotionController.FlushAccumulatedDeltas();
		return entity.characterMovement.ConstrainVectorToPlane(zero);
	}
}
