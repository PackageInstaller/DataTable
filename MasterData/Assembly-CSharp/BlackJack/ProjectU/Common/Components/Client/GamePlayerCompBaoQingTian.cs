using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompBaoQingTian : GamePlayerCompBaoQingTianBase, IGamePlayerCompBaoQingTian, IGamePlayerCompBaoQingTianBase, IGamePlayerComp, IGamePlayerBaoQingTianBase, IGamePlayerBaoQingTian
{
	public GamePlayerCompBaoQingTian(IGamePlayerCompOwner _1)
		: base(_1)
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

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}
}
