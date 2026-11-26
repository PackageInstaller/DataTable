using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class CurveJumpState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private Vector3 m_initVelocity;

	private float m_duration;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		TJumpGroup tJumpGroup = BattleConfigManager.jumpData.list.get_Item(0);
		if (entity.entity.data.entityType == EEntityType.Mount)
		{
			tJumpGroup = BattleConfigManager.jumpData.list.get_Item(1);
		}
		if (tJumpGroup != null)
		{
			TJump tJump = ((entity.entity.data.entityType != EEntityType.Mount) ? tJumpGroup.subGroups.get_Item(1) : tJumpGroup.subGroups.get_Item(0));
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
		if (!BattleManager.IsInBattle(m_entity))
		{
			CameraManager.isNeedShowFace = true;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_highCurve = null;
		m_distanceCurve = null;
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_velocity = Vector3.zero;
		m_initVelocity = Vector3.zero;
		m_duration = 0f;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.animator.GetCurrentStateName(0).Contains("Swim"))
		{
			entity.data.animator.Play("Jump_W");
			entity.state.SetBool(entity.state.globalData.Swim, v: false);
			entity.data.animator.SetBool(AnimParamHash.Swim, value: false);
			entity.data.characterControlProperty.swim = false;
			if (!BattleManager.IsInBattle(m_entity))
			{
				CameraFixedFollow obj = (CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow;
				CameraManager.isNeedShowFace = false;
				obj.ZoomOutWithTarget();
			}
		}
		else
		{
			entity.data.animator.CrossFadeInFixedTime("Jump", 0.1f);
		}
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		entity.characterMovement.PauseGroundConstraint(0.3f);
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		m_initVelocity = entity.data.moveProperty.moveDirection;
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
