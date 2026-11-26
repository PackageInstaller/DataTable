using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.Tower;

public class DeadState : BaseState
{
	private float m_deathAnimLength = -1f;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
		DeathLoopPlay();
		base.OnUpdate();
	}

	private void DeathLoopPlay()
	{
		if (!(m_deathAnimLength <= -1f))
		{
			m_deathAnimLength -= blackBoard.deltaTime;
			if (m_deathAnimLength <= 0f)
			{
				m_entity.entity.data.animator.CrossFade("Dead_Loop", 0.1f);
				m_deathAnimLength = -1f;
			}
		}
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

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.isDead, v: true);
		entity.state.lockState = false;
		entity.data.animator.lockState = false;
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanMove(canMove: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetCanRotate(canRotate: true);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float? animatorStateLength = entity.data.animator.GetAnimatorStateLength("Dead", 0);
		m_deathAnimLength = animatorStateLength ?? m_deathAnimLength;
		if (animatorStateLength.HasValue && m_data.unitConfig.corpseTime <= animatorStateLength.Value)
		{
			entity.data.SetCorpseTime(animatorStateLength.Value);
		}
		entity.data.animator.CrossFade("Dead", 0.1f);
		entity.state.SetBool(entity.state.globalData.isDead, v: false);
		entity.state.lockState = true;
		entity.data.animator.lockState = true;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
	}
}
