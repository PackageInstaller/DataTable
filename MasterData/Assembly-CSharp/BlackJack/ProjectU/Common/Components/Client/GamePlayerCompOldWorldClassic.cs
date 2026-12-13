using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompOldWorldClassic : GamePlayerCompOldWorldClassicBase, IGamePlayerCompOldWorldClassic, IGamePlayerCompOldWorldClassicBase, IGamePlayerComp, IGamePlayerOldWorldClassicBase, IGamePlayerOldWorldClassic
{
	private IOldWorldClassicDataContainer _0024xDb;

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
		_0024xDb = _0024fQB()._0024TQd() as IOldWorldClassicDataContainer;
		return true;
	}

	public void _0024ryd(GameFunctionType _1)
	{
		_0024Idc(_1);
	}

	public void _0024Ryd()
	{
		int  = 0;
		int _2 = 0;
		_0024kCe(out var _, out , out _2);
		_0024jdc(, _2);
	}
}
