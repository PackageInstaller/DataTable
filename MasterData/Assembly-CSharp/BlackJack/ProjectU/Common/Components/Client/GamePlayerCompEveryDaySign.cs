using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEveryDaySign : GamePlayerCompEveryDaySignBase, IGamePlayerCompEveryDaySign, IGamePlayerCompEveryDaySignBase, IGamePlayerComp, IGamePlayerEveryDaySignBase, IGamePlayerEveryDaySign
{
	private IEveryDaySignDataContainer _0024Qdb;

	public GamePlayerCompEveryDaySign(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Qdb = m_dcBase as IEveryDaySignDataContainer;
		return true;
	}

	public void _0024xVd(DateTime _1, int _1)
	{
		_0024Qdb._0024oXe(_1);
		_0024Qdb._0024hED(_1);
	}
}
