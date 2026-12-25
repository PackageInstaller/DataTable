using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueManual : GamePlayerCompCliqueManualBase, IGamePlayerCompCliqueManual, IGamePlayerCompCliqueManualBase, IGamePlayerComp, IGamePlayerCliqueManualBase, IGamePlayerCliqueManual
{
	private ICliqueManualDataContainer _0024Xdb;

	public GamePlayerCompCliqueManual(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Xdb = _0024NrB()._0024Mrd() as ICliqueManualDataContainer;
		return true;
	}

	public void _0024bwd(int p1)
	{
		_0024NqD(p1);
	}

	public IEnumerable<int> _0024Bwd()
	{
		return _0024Xdb._0024dFD();
	}

	public CliqueMissionInfo _0024cwd(int p1)
	{
		return _0024Xdb._0024sxe(p1);
	}

	public IEnumerable<int> _0024Cwd()
	{
		return _0024Xdb._0024eFD();
	}

	public IEnumerable<CliqueMissionInfo> _0024dwd()
	{
		return _0024Xdb._0024DFD();
	}
}
