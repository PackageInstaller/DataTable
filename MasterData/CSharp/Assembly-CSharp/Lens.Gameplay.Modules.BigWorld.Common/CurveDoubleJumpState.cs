using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class CurveDoubleJumpState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private TJumpGroup m_jumpGroup;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private Vector3 m_initVelocity;

	private float m_duration;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		m_jumpGroup = BattleConfigManager.jumpData.list.get_Item(0);
		if (entity.entity.data.entityType == EEntityType.Mount)
		{
			m_jumpGroup = BattleConfigManager.jumpData.list.get_Item(1);
		}
	}

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (m_currentTime >= m_entity.GetEntity<AliveEntity>().data.characterControlProperty.obstacleCheckInDoubleJumpDelayTime)
		{
			TryObstacleCrossing();
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 vector = Vector3.zero;
		if (m_distanceCurve != null)
		{
			if (!m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection.Equals(Vector3.zero))
			{
				m_initVelocity = m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection;
			}
			vector = m_initVelocity * (m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime));
			vector *= m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio;
		}
		if (m_highCurve != null)
		{
			vector.y = m_highCurve.Evaluate(m_currentTime) - m_highCurve.Evaluate(m_lastTime);
		}
		return vector / blackBoard.deltaTime;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_currentTime >= m_duration || m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded() || (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.PreCheckSwimming() && m_entity.GetEntity<AliveEntity>().characterMovement.velocity.y < 0f) || (m_entity.GetEntity<AliveEntity>().state.GetBool(m_entity.GetEntity<AliveEntity>().state.globalData.PartyWindArea) && m_velocity.y < -3f))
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
		EntityHandle player = m_entity.GetEntity<AliveEntity>().GetPlayer();
		if (player != null)
		{
			player.GetEntity<PlayerEntity>().data.doubleJump = true;
		}
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		m_initVelocity = m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection;
		if (m_jumpGroup != null)
		{
			Vector3 movementDirection = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection();
			TJump tJump;
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount)
			{
				tJump = m_jumpGroup.subGroups.get_Item(1);
			}
			else
			{
				int index = (movementDirection.Equals(Vector3.zero) ? 4 : 3);
				tJump = m_jumpGroup.subGroups.get_Item(index);
			}
			m_highCurve = tJump.highCurve;
			m_distanceCurve = tJump.distanceCurve;
			m_duration = tJump.duration;
		}
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("DoubleJump", 0.25f);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}

	public override void Move(bool addVelocity = false)
	{
		if (m_currentTime < m_duration)
		{
			SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
		}
	}
}
