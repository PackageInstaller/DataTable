using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompStarShift : GamePlayerCompStarShiftBase, IGamePlayerCompStarShift, IGamePlayerCompStarShiftBase, IGamePlayerComp, IGamePlayerStarShiftBase, IGamePlayerStarShift
{
	private IStarShiftDataContainer _0024pFb;

	public GamePlayerCompStarShift(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pFb = _0024NrB()._0024LRd() as IStarShiftDataContainer;
		return true;
	}
}
