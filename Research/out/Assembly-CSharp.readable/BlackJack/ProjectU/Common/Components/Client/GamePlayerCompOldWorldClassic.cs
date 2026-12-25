using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldWorldClassic : GamePlayerCompOldWorldClassicBase, IGamePlayerCompOldWorldClassic, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase, IGamePlayerOldWorldClassic
{
	private IOldWorldClassicDataContainer _0024Ueb;

	public GamePlayerCompOldWorldClassic(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ueb = _0024NrB()._0024VRd() as IOldWorldClassicDataContainer;
		return true;
	}

	public void _0024tzd(GameFunctionType p1)
	{
		_0024WDc(p1);
	}

	public void _0024Tzd()
	{
		int p = 0;
		int p2 = 0;
		_0024SDe(out var _, out p, out p2);
		_0024xDc(p, p2);
	}
}
