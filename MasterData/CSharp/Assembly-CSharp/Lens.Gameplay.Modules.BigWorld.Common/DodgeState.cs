namespace Lens.Gameplay.Modules.BigWorld.Common;

public class DodgeState : BaseState
{
	private int dodgeSkillId;

	private bool hasLeave;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		dodgeSkillId = -1;
	}

	public override void OnUpdate()
	{
		if (m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId != dodgeSkillId)
		{
			_ = m_entity.GetEntity<AliveEntity>().data.skillSyncInfo.skillState;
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

	private void OnLeave()
	{
		if (!hasLeave)
		{
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
			m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
			hasLeave = true;
		}
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		dodgeSkillId = 0;
		hasLeave = false;
	}

	protected override void EnterDefaultPose()
	{
		hasLeave = false;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
	}
}
