using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBaoQingTian : GamePlayerCompBaoQingTianBase, IGamePlayerCompBaoQingTian, IGamePlayerCompBaoQingTianBase, IGamePlayerComp, IGamePlayerBaoQingTianBase, IGamePlayerBaoQingTian
{
	public GamePlayerCompBaoQingTian(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}
}
