namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class SwimState : BaseWaterSurfaceState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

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

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
	}
}
