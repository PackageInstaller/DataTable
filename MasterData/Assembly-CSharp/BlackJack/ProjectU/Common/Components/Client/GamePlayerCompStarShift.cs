using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompStarShift : GamePlayerCompStarShiftBase, IGamePlayerCompStarShift, IGamePlayerCompStarShiftBase, IGamePlayerComp, IGamePlayerStarShiftBase, IGamePlayerStarShift
{
	private IStarShiftDataContainer _0024vdb;

	public GamePlayerCompStarShift(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024vdb = _0024kPB()._0024Gmd() as IStarShiftDataContainer;
		return true;
	}
}
