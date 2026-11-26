using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class NewExitState : BaseState
{
	public override StateDataType stateDataType => StateDataType.NewExitState;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	protected override void EnterDefaultPose()
	{
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}
}
