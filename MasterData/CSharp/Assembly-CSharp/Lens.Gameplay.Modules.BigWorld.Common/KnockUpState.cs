using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class KnockUpState : BaseState
{
	private bool hasLeave;

	private Vector3 m_dir;

	private float m_currentTime;

	private float m_duration;

	private AnimationCurve m_heightCurve;

	private AnimationCurve m_distanceCurve;

	private Vector3 m_velocity;

	private float m_lastTime;

	private float m_startHeight;

	private int m_knockUpId;

	private bool m_isLimitHeight;

	private float m_limitHeight;

	private bool m_hitIgnoreTimeScale;

	private float m_limitFallSpeed;

	private Vector3 m_gravityVelocity;

	private float m_lastDistanceSpeed;

	private float m_lastHeightSpeed;

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		if (m_currentTime > m_duration)
		{
			m_currentTime = m_duration;
			m_lastTime = m_currentTime - TimeManager.fixedDeltaTime;
		}
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (m_currentTime >= m_duration && m_entity.GetEntity<AliveEntity>().data.controlProperty.useGravity)
		{
			m_gravityVelocity += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector() * blackBoard.deltaTime;
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 zero = Vector3.zero;
		if (m_distanceCurve != null && m_distanceCurve.keys.Length != 0)
		{
			if (m_currentTime <= m_duration)
			{
				float num = m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime);
				m_lastDistanceSpeed = num / blackBoard.deltaTime;
			}
			zero += m_dir * m_lastDistanceSpeed;
		}
		if (m_heightCurve != null && m_heightCurve.keys.Length != 0)
		{
			if (m_currentTime <= m_duration)
			{
				float num2 = m_heightCurve.Evaluate(m_currentTime) - m_heightCurve.Evaluate(m_lastTime);
				if (m_isLimitHeight && num2 > 0f && m_entity.GetEntity<AliveEntity>().transform.position.y + num2 > m_entity.GetEntity<AliveEntity>().data.controlProperty.knockUpStartHeight + m_limitHeight)
				{
					num2 = m_entity.GetEntity<AliveEntity>().data.controlProperty.knockUpStartHeight + m_limitHeight - m_entity.GetEntity<AliveEntity>().transform.position.y;
					num2 = Mathf.Max(num2, 0f - m_limitFallSpeed);
				}
				m_lastHeightSpeed = num2 / blackBoard.deltaTime;
			}
			zero.y = m_lastHeightSpeed;
		}
		return zero;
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

	public override void Enter(IFsmArgs args)
	{
		KnockUpStateArgs knockUpStateArgs = blackBoard.knockUpStateArgs;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_gravityVelocity = Vector3.zero;
		m_dir = knockUpStateArgs.dir;
		m_knockUpId = knockUpStateArgs.id;
		if (knockUpStateArgs.knockBackConfig != null)
		{
			m_duration = knockUpStateArgs.knockBackConfig.duration;
			m_distanceCurve = knockUpStateArgs.knockBackConfig.distanceCurve;
			m_heightCurve = knockUpStateArgs.knockBackConfig.heightCurve;
			m_isLimitHeight = knockUpStateArgs.knockBackConfig.isLimitHeight;
			m_limitHeight = knockUpStateArgs.knockBackConfig.limitHeight;
			m_hitIgnoreTimeScale = knockUpStateArgs.hitIgnoreTimeScale;
			m_limitFallSpeed = knockUpStateArgs.knockBackConfig.limitFallSpeed;
		}
		base.Enter(args);
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
		OnLeave();
		base.Leave(toStateId);
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.KnockUp);
			if (m_entity.GetEntity<AliveEntity>().data is HeroData heroData)
			{
				heroData.SetUnderControlWarningState(EUnderControlWarningType.EKnockUp, isAdd: false);
			}
			if (m_hitIgnoreTimeScale)
			{
				TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: false, m_entity.GetEntity<AliveEntity>().data.entityId);
			}
			hasLeave = true;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_heightCurve = null;
		m_distanceCurve = null;
		hasLeave = false;
		m_dir = Vector3.zero;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_duration = 0f;
		m_velocity = Vector3.zero;
		m_startHeight = 0f;
		m_knockUpId = 0;
		m_isLimitHeight = false;
		m_limitHeight = 0f;
		m_hitIgnoreTimeScale = false;
		m_limitFallSpeed = 0f;
		m_lastDistanceSpeed = 0f;
		m_lastHeightSpeed = 0f;
		m_gravityVelocity = Vector3.zero;
	}

	protected override void EnterDefaultPose()
	{
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.KnockUp);
		if (m_entity.GetEntity<AliveEntity>().data is HeroData heroData)
		{
			heroData.SetUnderControlWarningState(EUnderControlWarningType.EKnockUp, isAdd: true);
		}
		m_entity.GetEntity<AliveEntity>().data.animator.Play("KnockUp", -1, BattleConfigManager.Data.knockUpNormalizedTime);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
		if (m_hitIgnoreTimeScale)
		{
			TimeScaleManager.SetEntityIgnoreGlobalTimeScale(isIgnore: true, m_entity.GetEntity<AliveEntity>().data.entityId);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		SetVelocity((m_currentTime >= m_duration) ? (m_velocity + m_gravityVelocity) : m_velocity);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
		CheckPetOnGround();
	}

	private void CheckPetOnGround()
	{
		if (m_entity.GetEntity<AliveEntity>() is PetEntity)
		{
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.CanMove, m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove);
		}
	}
}
