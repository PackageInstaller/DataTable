using System.Linq;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCrossword : GamePlayerCompCrosswordBase, IGamePlayerCompCrossword, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase, IGamePlayerCrossword
{
	private ICrosswordDataContainer _0024edb;

	public GamePlayerCompCrossword(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024edb = _0024fQB()._0024oQd() as ICrosswordDataContainer;
		return true;
	}

	public bool _0024Jvd(int _1)
	{
		return _0024edb._0024xwe().Contains(_1);
	}

	public int _0024kvd()
	{
		return _0024edb._0024Vwe();
	}
}
