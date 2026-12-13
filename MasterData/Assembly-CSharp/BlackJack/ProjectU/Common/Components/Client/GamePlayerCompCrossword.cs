using System.Linq;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCrossword : GamePlayerCompCrosswordBase, IGamePlayerCompCrossword, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase, IGamePlayerCrossword
{
	private ICrosswordDataContainer _0024Ibb;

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
		_0024Ibb = _0024kPB()._0024lmd() as ICrosswordDataContainer;
		return true;
	}

	public bool _0024FQd(int _1)
	{
		return _0024Ibb._0024dqe().Contains(_1);
	}

	public int _0024gQd()
	{
		return _0024Ibb._0024Bqe();
	}
}
