using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class DodgeState : BaseState
{
	public new MyFloat time { get; set; }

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
	}

	protected override void EnterDefaultPose()
	{
	}
}
