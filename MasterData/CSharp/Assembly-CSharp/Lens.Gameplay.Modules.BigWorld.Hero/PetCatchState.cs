using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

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
		if (!AzurWorld.NestCoopKiboDuelMgr.IsInKiboDuel() || !AzurWorld.NestCoopKiboDuelMgr.isStarLinkEnd)
		{
			m_data.animator.CrossFade("Idle", 0.25f);
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}
}
