using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class CurveStandJumpState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private float m_duration;

	private JumpType m_jumpType;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		TJumpGroup tJumpGroup = BattleConfigManager.jumpData.list.get_Item(0);
		if (tJumpGroup != null)
		{
			TJump tJump = tJumpGroup.subGroups.get_Item(0);
			m_highCurve = tJump.highCurve;
			m_distanceCurve = tJump.distanceCurve;
			m_duration = tJump.duration;
		}
	}

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (m_currentTime >= m_entity.GetEntity<AliveEntity>().data.characterControlProperty.obstacleCheckInJumpDelayTime)
		{
			TryObstacleCrossing();
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 zero = Vector3.zero;
		if (m_highCurve != null)
		{
			zero.y = (m_highCurve.Evaluate(m_currentTime) - m_highCurve.Evaluate(m_lastTime)) / blackBoard.deltaTime;
		}
		return zero;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_currentTime >= m_duration || m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded() || (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.PreCheckSwimming() && m_entity.GetEntity<AliveEntity>().characterMovement.velocity.y < 0f))
		{
			return true;
		}
		return false;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_highCurve = null;
		m_distanceCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.CrossFadeInFixedTime("Jump", 0.1f);
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		entity.characterMovement.PauseGroundConstraint(0.3f);
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		if (entity.data.isMainControl)
		{
			EntityManager.GetAliveEntity(entity.data.playerId).GetEntity<PlayerEntity>().data.SetObstacleCrossingCount(0);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		if (m_currentTime < m_duration)
		{
			SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
