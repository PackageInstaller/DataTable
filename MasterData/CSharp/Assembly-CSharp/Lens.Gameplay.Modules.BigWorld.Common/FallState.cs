using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FallState : BaseState
{
	private const float InheritMaxMagnitude = 20f;

	private float m_enterSpeed;

	private bool m_isNotFalling;

	private float DecreaseSpeed => BattleConfigManager.Data.fallInheritSpeedDecreaseSpeed;

	private float DecreaseRatio => BattleConfigManager.Data.fallInheritSpeedDecreaseSpeedRatio;

	private bool InheritSpeed
	{
		get
		{
			if (BattleConfigManager.Data.openFallInheritSpeed)
			{
				return m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount;
			}
			return false;
		}
	}

	public override void OnUpdate()
	{
		if (m_isNotFalling)
		{
			m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			m_isNotFalling = false;
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetBool(AnimParamHash.Fall, value: true);
		entity.data.animator.SetBool(AnimParamHash.FallHigh, value: false);
		if (InheritSpeed)
		{
			Vector3 velocity = entity.characterMovement.velocity;
			velocity.y = 0f;
			m_enterSpeed = Vector3.ClampMagnitude(velocity, 20f).magnitude;
			if (m_enterSpeed > DecreaseSpeed)
			{
				m_enterSpeed = DecreaseSpeed + (m_enterSpeed - DecreaseSpeed) * DecreaseRatio;
			}
		}
		if (entity.data.isMainControl)
		{
			EntityManager.GetAliveEntity(entity.data.playerId).GetEntity<PlayerEntity>().data.SetObstacleCrossingCount(0);
		}
		m_isNotFalling = entity.data.animator.GetCurrentStateName(0) != "Fall";
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Fall, value: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FallHigh, value: false);
		m_isNotFalling = false;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (InheritSpeed)
		{
			return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * m_enterSpeed;
		}
		return base.CalcDesiredVelocity();
	}
}
