namespace Lens.Gameplay.Modules.BigWorld.Common;

public class EntryState : BaseState
{
	private float m_duration;

	public override void OnUpdate()
	{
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

	public override void Move(bool addVelocity = false)
	{
		m_duration += blackBoard.deltaTime;
		if (m_duration > 3f)
		{
			m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Idle);
		}
		else
		{
			base.Move(addVelocity);
		}
	}

	public override void Leave(long toStateId)
	{
		m_duration = 0f;
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_duration = 0f;
		m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle");
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
	}
}
