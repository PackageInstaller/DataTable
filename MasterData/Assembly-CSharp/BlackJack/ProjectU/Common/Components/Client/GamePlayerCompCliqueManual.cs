using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueManual : GamePlayerCompCliqueManualBase, IGamePlayerCompCliqueManual, IGamePlayerCompCliqueManualBase, IGamePlayerComp, IGamePlayerCliqueManualBase, IGamePlayerCliqueManual
{
	private ICliqueManualDataContainer _0024Ebb;

	public GamePlayerCompCliqueManual(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Ebb = _0024kPB()._0024HLd() as ICliqueManualDataContainer;
		return true;
	}

	public void _0024vqd(int _1)
	{
		_0024VJD(_1);
	}

	public IEnumerable<int> _0024Vqd()
	{
		return _0024Ebb._0024DZd();
	}

	public CliqueMissionInfo _0024wqd(int _1)
	{
		return _0024Ebb._0024jPe(_1);
	}

	public IEnumerable<int> _0024Wqd()
	{
		return _0024Ebb._0024EZd();
	}

	public IEnumerable<CliqueMissionInfo> _0024xqd()
	{
		return _0024Ebb._0024eZd();
	}
}
