namespace Lens.Gameplay.Modules.BigWorld.Common;

public class GroundState : BaseState
{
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

	protected override void EnterDefaultPose()
	{
	}
}
