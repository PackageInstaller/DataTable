using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CoolRunningDoubleJump : BaseState
{
	protected AnimationCurve p_doubleJumpUpCurve;

	protected float p_duration;

	private Vector3 m_lastForward;

	private Vector3 m_currentVelocity;

	private float m_maxHorizontalMaxAngle = 45f;

	private float m_maxVerticalMaxAngle = 45f;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		MountEntity entity2 = m_entity.GetEntity<MountEntity>();
		if (entity2 != null && entity2.data.mountControlConfig != null)
		{
			p_doubleJumpUpCurve = entity2.data.mountControlConfig.groundMoveParam.doubleJumpUpCurve;
			p_duration = p_doubleJumpUpCurve.keys[p_doubleJumpUpCurve.length - 1].time;
		}
	}

	protected override void EnterDefaultPose()
	{
		m_lastForward = Vector3.zero;
		m_currentVelocity = Vector3.zero;
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		entity.characterMovement.PauseGroundConstraint();
		entity.data.animator.CrossFade("CoolRunningDoubleJump", entity.data.mountControlConfig.doubleJumpNormalizedTransitionTime, -1, entity.data.mountControlConfig.doubleJumpNormalizedOffsetTime);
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
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		base.Leave(toStateId);
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_lastForward = entity.data.transform.forward;
		m_currentVelocity = CalcDesiredVelocity();
		SetVelocity(m_currentVelocity, immediatelyMove: true, blackBoard.deltaTime);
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
		Vector3 zero = Vector3.zero;
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += m_entity.GetEntity<AliveEntity>().LogicRotation * m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += m_entity.GetEntity<AliveEntity>().LogicForward * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RailMove) == EFsmCharacterVelocityType.RailMove && blackBoard.deltaTime > 0f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			zero += entity.data.moveProperty.railControl.GetRailVelocity(blackBoard.deltaTime, entity.data.aliveProperty.SpeedReviseRatio, entity.data.moveProperty.railOffset);
		}
		return zero + blackBoard.skillVelocity;
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 zero = Vector3.zero;
		if (p_doubleJumpUpCurve != null)
		{
			zero.y = GetCurveDiff(p_doubleJumpUpCurve, time, lastTime) * m_data.aliveProperty.GetBattlePropertyCurrentValue(39, isRatio: true);
		}
		return zero / blackBoard.deltaTime;
	}

	public float GetCurveDiff(AnimationCurve curve, float time, float lastTime)
	{
		if (curve == null)
		{
			return 0f;
		}
		if (time > curve.keys[curve.length - 1].time)
		{
			lastTime = Mathf.Clamp(curve.keys[curve.length - 1].time - (time - lastTime), 0f, curve.keys[curve.length - 1].time);
			return curve.Evaluate(curve.keys[curve.length - 1].time) - curve.Evaluate(lastTime);
		}
		return curve.Evaluate(time) - curve.Evaluate(lastTime);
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
		Vector3 normalized = m_currentVelocity.toXZ().normalized;
		Vector3 normalized2 = m_lastForward.normalized;
		float num = entity.data.characterControlProperty.flyRotationRate * 2f;
		float num2 = Vector3.SignedAngle(normalized2, normalized, Vector3.up);
		if (Mathf.Abs(num2) > 1f)
		{
			blackBoard.targetHorizontalAxis = num2 / m_maxHorizontalMaxAngle;
			blackBoard.targetHorizontalAxis = Mathf.Clamp(blackBoard.targetHorizontalAxis, -1f, 1f);
		}
		else
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * blackBoard.deltaTime);
		float currentSpeed = entity.data.moveProperty.railControl.GetCurrentSpeed();
		float stateRootMotionSpeed = entity.data.animator.GetStateRootMotionSpeed(entity.data.moveProperty.isFastRun ? "CoolRunningFastMove" : "CoolRunningMove");
		float value = currentSpeed * entity.data.aliveProperty.SpeedReviseRatio / stateRootMotionSpeed;
		entity.SetAnimatorBool(AnimParamHash.FastRun, entity.data.moveProperty.isFastRun);
		entity.SetAnimatorFloat(AnimParamHash.RunSpeedRate, value);
		entity.SetAnimatorFloat(AnimParamHash.StraightAngle, blackBoard.straightAngle);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		(m_entity.GetEntity<MountEntity>()?.data.rider?.GetEntity<AliveEntity>())?.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		return m_entity.GetEntity<AliveEntity>().LogicPosition;
	}

	public override bool CanLeave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return false;
		}
		if (time >= p_duration || entity.data.characterControlProperty.IsGrounded() || (entity.data.characterControlProperty.PreCheckSwimming() && entity.characterMovement.velocity.y < 0f))
		{
			return true;
		}
		return false;
	}
}
