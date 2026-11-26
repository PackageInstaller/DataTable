using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CoolRunningMove : BaseState
{
	private Vector3 m_lastVelocity;

	private Vector3 m_currentVelocity;

	private float m_maxHorizontalMaxAngle = 45f;

	private float m_maxVerticalMaxAngle = 45f;

	protected override void EnterDefaultPose()
	{
		m_lastVelocity = Vector3.zero;
		m_currentVelocity = Vector3.zero;
		EFsmStateType previousState = m_entity.GetEntity<AliveEntity>().state.GetPreviousState();
		if (previousState == EFsmStateType.CoolRunningJump || previousState == EFsmStateType.CoolRunningDoubleJump || previousState == EFsmStateType.CoolRunningJumpLoop)
		{
			MediaPackUtility.MediaPackPlay(BattleConfigManager.Data.coolRunningJumpLandMediaPack, m_entity, 2f);
		}
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_lastVelocity = entity.data.transform.forward;
		m_currentVelocity = CalcDesiredVelocity();
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.useGravity && !m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
		{
			Falling(m_currentVelocity);
			m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
		}
		else
		{
			SetVelocity(m_currentVelocity, immediatelyMove: true, blackBoard.deltaTime);
		}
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
		Vector3 vector = Vector3.zero;
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			vector += m_entity.GetEntity<AliveEntity>().LogicRotation * m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			vector += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			vector += m_entity.GetEntity<AliveEntity>().LogicForward * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			vector += CalcDesiredCurveVelocity();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RailMove) == EFsmCharacterVelocityType.RailMove && blackBoard.deltaTime > 0f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			float num = vector.x;
			Vector2 normalized = blackBoard.movementInput.normalized;
			if (normalized.sqrMagnitude > 0f)
			{
				if (Vector3.Angle(entity.transform.forward, CameraManager.mainCamera.transform.forward.toXZ()) > 90f)
				{
					normalized.x = 0f - normalized.x;
				}
				num += normalized.x * BattleConfigManager.Data.coolRunningHorizontalSpeed * blackBoard.deltaTime;
			}
			Vector3 railOffset = entity.data.moveProperty.railOffset;
			float value = railOffset.x + num;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			railOffset.x = Mathf.Clamp(value, 0f - currentRadius, currentRadius);
			entity.data.moveProperty.railOffset = railOffset;
			vector = (entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset) - entity.transform.position) / blackBoard.deltaTime;
			vector.y = 0f;
		}
		return vector + blackBoard.skillVelocity;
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
		float coolRunningHorizontalAniRatio = BattleConfigManager.Data.coolRunningHorizontalAniRatio;
		Vector2 normalized = blackBoard.movementInput.normalized;
		if (Vector3.Angle(entity.transform.forward, CameraManager.mainCamera.transform.forward.toXZ()) > 90f)
		{
			normalized.x = 0f - normalized.x;
		}
		if (normalized.x != 0f)
		{
			blackBoard.targetHorizontalAxis = ((normalized.x > 0f) ? 1 : (-1));
		}
		else
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, coolRunningHorizontalAniRatio * blackBoard.deltaTime);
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
}
