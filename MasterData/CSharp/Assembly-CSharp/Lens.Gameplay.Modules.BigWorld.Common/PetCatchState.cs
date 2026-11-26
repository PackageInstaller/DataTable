namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PetCatchState : BaseState
{
	protected override void EnterDefaultPose()
	{
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle");
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}
}
