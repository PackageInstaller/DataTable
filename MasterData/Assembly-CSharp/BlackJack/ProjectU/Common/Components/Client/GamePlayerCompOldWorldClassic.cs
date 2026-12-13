using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldWorldClassic : GamePlayerCompOldWorldClassicBase, IGamePlayerCompOldWorldClassic, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase, IGamePlayerOldWorldClassic
{
	private IOldWorldClassicDataContainer _0024Acb;

	public GamePlayerCompOldWorldClassic(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Acb = _0024kPB()._0024Qmd() as IOldWorldClassicDataContainer;
		return true;
	}

	public void _0024hTd(GameFunctionType _1)
	{
		_0024jAc(_1);
	}

	public void _0024HTd()
	{
		int  = 0;
		int _2 = 0;
		_0024mxD(out var _, out , out _2);
		_0024JAc(, _2);
	}
}
