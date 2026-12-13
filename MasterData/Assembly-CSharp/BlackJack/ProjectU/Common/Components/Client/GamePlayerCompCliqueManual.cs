using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueManual : GamePlayerCompCliqueManualBase, IGamePlayerCompCliqueManual, IGamePlayerCompCliqueManualBase, IGamePlayerComp, IGamePlayerCliqueManualBase, IGamePlayerCliqueManual
{
	private ICliqueManualDataContainer _0024adb;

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
		_0024adb = _0024fQB()._0024Kqd() as ICliqueManualDataContainer;
		return true;
	}

	public void _0024zUd(int _1)
	{
		_0024LpD(_1);
	}

	public IEnumerable<int> _0024ZUd()
	{
		return _0024adb._0024bED();
	}

	public CliqueMissionInfo _0024avd(int _1)
	{
		return _0024adb._0024dwe(_1);
	}

	public IEnumerable<int> _0024Avd()
	{
		return _0024adb._0024cED();
	}

	public IEnumerable<CliqueMissionInfo> _0024bvd()
	{
		return _0024adb._0024BED();
	}
}
