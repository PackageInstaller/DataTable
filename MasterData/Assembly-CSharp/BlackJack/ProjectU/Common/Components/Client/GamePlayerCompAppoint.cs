using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAppoint : GamePlayerCompAppointBase, IGamePlayerCompAppoint, IGamePlayerCompAppointBase, IGamePlayerComp, IGamePlayerAppointBase, IGamePlayerAppoint
{
	private IAppointDataContainer _0024Wcb;

	private IGamePlayerCompBag _0024xcb;

	public GamePlayerCompAppoint(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Wcb = _0024fQB()._0024iQd() as IAppointDataContainer;
		_0024xcb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024WSd(int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		_0024DlB(_1, _1, _1, _1, _1);
	}

	public void _0024xSd()
	{
		_0024elB();
	}

	public void _0024XSd(GameFunctionType _1, bool _1)
	{
		_0024ElB(_1, _1);
	}

	public void _0024ySd(GameFunctionType _1)
	{
		_0024flB(_1);
	}

	public void _0024YSd(int _1)
	{
		_0024FlB(_1);
	}

	public void _0024zSd(int _1)
	{
		_0024ClB(_1);
	}

	public void _0024ZSd()
	{
		_0024glB();
	}

	public void _0024atd(AppointCompleteInfo _1)
	{
		_0024xcb._0024Ptd(_1.Rewards);
		_0024HlB(_1);
	}

	public AppointInfo _0024Atd()
	{
		return _0024Wcb._0024Ise();
	}

	public int _0024btd()
	{
		return _0024Wcb._0024Jse();
	}

	public int _0024Btd()
	{
		return _0024Wcb._0024Kse();
	}

	public List<GameFunctionType> _0024ctd()
	{
		return _0024Wcb._0024Lse();
	}

	public GameFunctionType _0024Ctd()
	{
		return _0024Wcb._0024Mse();
	}
}
