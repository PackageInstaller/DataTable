using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class TakeOffState : BaseAirState
{
	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 velocity = CalcDesiredVelocity();
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		blackBoard.limitInputPlanar = true;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
	}

	protected override void EnterDefaultPose()
	{
		blackBoard.limitInputPlanar = false;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.characterMovement.velocity = CalcDesiredVelocity();
		entity.characterMovement.constrainToGround = false;
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		entity.CrossFade("TakeOff", 0.25f);
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		AliveEntity aliveEntity = entity2?.data.rider?.GetEntity<AliveEntity>();
		if (entity2 == null || aliveEntity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		aliveEntity.characterMovement.PauseGroundConstraint();
		aliveEntity.data.animator.SetOverrideTypeId(entity2.data.mountControlConfig.flyRiderOverrideIndex);
		entity2.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
	}

	protected override void HandlePlayerInput_localControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		int flyVerticalDir = blackBoard.flyVerticalDir;
		if (entity.state.globalData.movementInput != Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		float magnitude = blackBoard.movementDirection.magnitude;
		blackBoard.targetHorizontalAxis = 0f;
		blackBoard.targetVerticalAxis = 0f;
		blackBoard.straightAngle = 0f;
		float num = entity.data.characterControlProperty.flyRotationRate;
		float num2 = entity.data.characterControlProperty.flyRotationRate;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		if (vector != Vector3.zero)
		{
			blackBoard.targetHorizontalAxis = Mathf.Clamp(Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up) / 30f, -1f, 1f);
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (blackBoard.movementDirection != Vector3.zero)
		{
			blackBoard.targetVerticalAxis = Mathf.Clamp((90f - Vector3.Angle(blackBoard.movementDirection, Vector3.up)) / 30f, blackBoard.flyVerticalMin, 1f);
		}
		if (flyVerticalDir != 0)
		{
			blackBoard.targetVerticalAxis = Mathf.Max(flyVerticalDir, blackBoard.flyVerticalMin);
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < 0.16f)
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < Mathf.Abs(blackBoard.horizontalAxis))
		{
			num = entity.data.characterControlProperty.rotationResetRate;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < 0.16f)
		{
			blackBoard.targetVerticalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < Mathf.Abs(blackBoard.verticalAxis))
		{
			num2 = entity.data.characterControlProperty.rotationResetRate;
		}
		if (entity.state.globalData.movementInput == Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * Time.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, num2 * Time.deltaTime);
		blackBoard.speedRate = Mathf.SmoothStep(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		int flyVerticalDir = blackBoard.flyVerticalDir;
		if (entity.state.globalData.movementDirection != Vector3.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		float magnitude = blackBoard.movementDirection.magnitude;
		blackBoard.targetHorizontalAxis = 0f;
		blackBoard.targetVerticalAxis = 0f;
		blackBoard.straightAngle = 0f;
		float num = entity.data.characterControlProperty.flyRotationRate;
		float num2 = entity.data.characterControlProperty.flyRotationRate;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		if (vector != Vector3.zero)
		{
			blackBoard.targetHorizontalAxis = Mathf.Clamp(Vector3.SignedAngle(entity.transform.forward, vector, Vector3.up) / 30f, -1f, 1f);
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (blackBoard.movementDirection != Vector3.zero)
		{
			blackBoard.targetVerticalAxis = Mathf.Clamp((90f - Vector3.Angle(blackBoard.movementDirection, Vector3.up)) / 30f, blackBoard.flyVerticalMin, 1f);
		}
		if (flyVerticalDir != 0)
		{
			blackBoard.targetVerticalAxis = Mathf.Max(flyVerticalDir, blackBoard.flyVerticalMin);
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < 0.16f)
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetHorizontalAxis) < Mathf.Abs(blackBoard.horizontalAxis))
		{
			num = entity.data.characterControlProperty.rotationResetRate;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < 0.16f)
		{
			blackBoard.targetVerticalAxis = 0f;
		}
		if (Mathf.Abs(blackBoard.targetVerticalAxis) < Mathf.Abs(blackBoard.verticalAxis))
		{
			num2 = entity.data.characterControlProperty.rotationResetRate;
		}
		if (entity.state.globalData.movementInput == Vector2.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * Time.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, num2 * Time.deltaTime);
		blackBoard.speedRate = Mathf.SmoothStep(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		entity.SetAnimatorFloat(AnimParamHash.InputDirectionMagnitude, magnitude);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		entity.data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}
}
