using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class FlightTravelMoveState : BaseState
{
	private Vector3 m_lastForward;

	private Vector3 m_currentVelocity;

	private float m_maxHorizontalMaxAngle = 45f;

	private float m_maxVerticalMaxAngle = 45f;

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		entity.characterMovement.PauseGroundConstraint();
		m_lastForward = entity.data.transform.forward;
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
		Vector3 vector = CalcDesiredVelocity();
		if (vector.sqrMagnitude > 0f)
		{
			vector.z = 0f;
			Vector3 vector2 = m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset + vector * blackBoard.deltaTime;
			float currentRadius = m_entity.GetEntity<AliveEntity>().data.moveProperty.railControl.GetCurrentRadius();
			m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset = Vector3.ClampMagnitude(vector2, currentRadius);
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset = Vector3.Slerp(m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, Vector3.zero, blackBoard.deltaTime);
		}
		m_lastForward = entity.data.transform.forward;
		Vector3 currentPosition = entity.data.moveProperty.railControl.GetCurrentPosition(entity.data.moveProperty.railOffset);
		m_entity.GetEntity<AliveEntity>().SetWorldPosition(currentPosition);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		return zero;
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
		Vector3 normalized3 = m_lastForward.normalized;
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
	}

	public override Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		return m_entity.GetEntity<AliveEntity>().LogicPosition;
	}
}
