using System.Linq;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompCrossword : GamePlayerCompCrosswordBase, IGamePlayerCompCrossword, IGamePlayerCompCrosswordBase, IGamePlayerComp, IGamePlayerCrosswordBase, IGamePlayerCrossword
{
	private ICrosswordDataContainer _0024BDb;

	public GamePlayerCompCrossword(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024BDb = _0024NrB()._0024qRd() as ICrosswordDataContainer;
		return true;
	}

	public bool _0024Lwd(int p1)
	{
		return _0024BDb._0024mXe().Contains(p1);
	}

	public int _0024mwd()
	{
		return _0024BDb._0024KXe();
	}
}
