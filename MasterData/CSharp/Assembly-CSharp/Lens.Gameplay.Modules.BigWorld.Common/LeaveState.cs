namespace Lens.Gameplay.Modules.BigWorld.Common;

public class LeaveState : BaseState
{
	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override void LateFixedUpdate()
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
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle");
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().state.ResetDefaultParameter();
	}

	public override void Move(bool addVelocity = false)
	{
	}
}
