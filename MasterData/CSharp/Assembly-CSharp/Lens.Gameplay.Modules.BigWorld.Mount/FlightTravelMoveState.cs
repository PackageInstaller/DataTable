using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class FlightTravelMoveState : BaseState
{
	private Vector3 m_lastVelocity;

	private Vector3 m_currentVelocity;

	private float m_maxHorizontalMaxAngle = 45f;

	private float m_maxVerticalMaxAngle = 45f;

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_lastVelocity = Vector3.zero;
		m_currentVelocity = Vector3.zero;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_lastVelocity = entity.data.transform.forward;
		m_currentVelocity = CalcDesiredVelocity();
		m_entity.GetEntity<AliveEntity>().SetWorldPosition(m_entity.GetEntity<AliveEntity>().LogicPosition + m_currentVelocity * blackBoard.deltaTime);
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
			Vector3 vector2 = vector;
			vector2.z = 0f;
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
				vector2 += normalized.ToVector3() * BattleConfigManager.Data.flightTravelHorizontalSpeed;
			}
			vector2 += 3 * blackBoard.flyVerticalDir * Vector3.up;
			Vector3 vector3 = entity.data.moveProperty.railOffset + vector2 * blackBoard.deltaTime;
			float currentRadius = entity.data.moveProperty.railControl.GetCurrentRadius();
			entity.data.moveProperty.railOffset = Vector3.ClampMagnitude(vector3, currentRadius);
			vector = (entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset) - entity.transform.position) / blackBoard.deltaTime;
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
		Vector3 normalized = m_currentVelocity.normalized;
		Vector3 normalized2 = m_currentVelocity.toXZ().normalized;
		Vector3 normalized3 = m_lastVelocity.normalized;
		float num = entity.data.characterControlProperty.flyRotationRate * 2f;
		float num2 = entity.data.characterControlProperty.flyRotationRate * 2f;
		float num3 = Vector3.SignedAngle(normalized3, normalized2, Vector3.up);
		if (Mathf.Abs(num3) > 1f)
		{
			blackBoard.targetHorizontalAxis = num3 / m_maxHorizontalMaxAngle;
			blackBoard.targetHorizontalAxis = Mathf.Clamp(blackBoard.targetHorizontalAxis, -1f, 1f);
		}
		else
		{
			blackBoard.targetHorizontalAxis = 0f;
		}
		float num4 = 90f - Vector3.Angle(normalized, Vector3.up);
		if (Mathf.Abs(num4) > 1f)
		{
			blackBoard.targetVerticalAxis = num4 / m_maxVerticalMaxAngle;
			blackBoard.targetVerticalAxis = Mathf.Clamp(blackBoard.targetVerticalAxis, blackBoard.flyVerticalMin, 1f);
		}
		else
		{
			blackBoard.targetVerticalAxis = 0f;
		}
		blackBoard.horizontalAxis = Mathf.Lerp(blackBoard.horizontalAxis, blackBoard.targetHorizontalAxis, num * blackBoard.deltaTime);
		blackBoard.verticalAxis = Mathf.Lerp(blackBoard.verticalAxis, blackBoard.targetVerticalAxis, num2 * blackBoard.deltaTime);
		float value = Mathf.Clamp(entity.data.moveProperty.railControl.GetCurrentSpeed() * entity.data.aliveProperty.SpeedReviseRatio / entity.data.aliveProperty.moveSpeed, 0f, 1.1f);
		entity.SetAnimatorFloat(AnimParamHash.RunSpeedRate, value);
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		entity.SetAnimatorFloat(AnimParamHash.StraightAngle, blackBoard.straightAngle);
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
		entity.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		entity.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
		entity.SetAnimatorInteger(AnimParamHash.FlyVerticalDir, Mathf.Max(blackBoard.flyVerticalDir, blackBoard.flyVerticalMin));
		AliveEntity aliveEntity = m_entity.GetEntity<MountEntity>()?.data.rider?.GetEntity<AliveEntity>();
		aliveEntity?.SetAnimatorFloat(AnimParamHash.HorizontalAxis, blackBoard.horizontalAxis);
		aliveEntity?.SetAnimatorFloat(AnimParamHash.VerticalAxis, blackBoard.verticalAxis);
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		return m_entity.GetEntity<AliveEntity>().LogicPosition;
	}
}
