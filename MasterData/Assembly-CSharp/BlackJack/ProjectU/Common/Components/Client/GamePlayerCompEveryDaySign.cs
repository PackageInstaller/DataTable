using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEveryDaySign : GamePlayerCompEveryDaySignBase, IGamePlayerCompEveryDaySign, IGamePlayerCompEveryDaySignBase, IGamePlayerComp, IGamePlayerEveryDaySignBase, IGamePlayerEveryDaySign
{
	private IEveryDaySignDataContainer _0024oDb;

	public GamePlayerCompEveryDaySign(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024oDb = m_dcBase as IEveryDaySignDataContainer;
		return true;
	}

	public void _0024zWd(DateTime p1, int p2)
	{
		_0024oDb._0024dze(p1);
		_0024oDb._0024jFD(p2);
	}
}
