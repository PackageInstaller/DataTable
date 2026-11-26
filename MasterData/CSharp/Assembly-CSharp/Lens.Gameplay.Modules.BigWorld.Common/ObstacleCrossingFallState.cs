namespace Lens.Gameplay.Modules.BigWorld.Common;

public class ObstacleCrossingFallState : BaseState
{
	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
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
	}

	protected override void EnterDefaultPose()
	{
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
