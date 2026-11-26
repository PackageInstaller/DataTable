namespace Lens.Gameplay.Modules.BigWorld.Common;

public class AnyState : BaseState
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

	protected override void EnterDefaultPose()
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}
}
