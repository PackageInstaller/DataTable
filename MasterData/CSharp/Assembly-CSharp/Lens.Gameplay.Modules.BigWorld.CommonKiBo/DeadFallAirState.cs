using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class DeadFallAirState : BaseState
{
	private float m_fallTime;

	private readonly float MAX_FALL_TIME = 10f;

	private bool setGravity;

	private float deadTime;

	protected override void EnterDefaultPose()
	{
		setGravity = false;
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
		{
			m_fallTime = MAX_FALL_TIME;
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Dead_Start_Air", 0.1f);
			deadTime = m_entity.GetEntity<AliveEntity>().data.animator.GetAnimatorStateLength("Dead_Start_Air", 0).Value;
			m_entity.GetEntity<AliveEntity>().data.SetCorpseTime(MAX_FALL_TIME);
		}
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: true);
	}

	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_fallTime += blackBoard.deltaTime;
			if (m_fallTime >= MAX_FALL_TIME - 1f)
			{
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Dead);
			}
			if (!setGravity && m_fallTime >= deadTime)
			{
				setGravity = true;
				m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = true;
				m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
			base.OnUpdate();
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return false;
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.SetCorpseTime(m_data.unitConfig.corpseTime);
		if (m_fallTime >= MAX_FALL_TIME - 1f || !m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			m_entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime("Dead_Air", 0.1f);
		}
		m_fallTime = 0f;
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetIgnoreEntityBlock(_ignoreEntityBlock: false);
	}
}
