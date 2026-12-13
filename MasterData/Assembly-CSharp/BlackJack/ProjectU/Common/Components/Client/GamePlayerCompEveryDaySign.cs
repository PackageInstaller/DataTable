using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEveryDaySign : GamePlayerCompEveryDaySignBase, IGamePlayerCompEveryDaySign, IGamePlayerCompEveryDaySignBase, IGamePlayerComp, IGamePlayerEveryDaySignBase, IGamePlayerEveryDaySign
{
	private IEveryDaySignDataContainer _0024vbb;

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
		_0024vbb = m_dcBase as IEveryDaySignDataContainer;
		return true;
	}

	public void _0024trd(DateTime _1, int _1)
	{
		_0024vbb._0024ure(_1);
		_0024vbb._0024JZd(_1);
	}
}
