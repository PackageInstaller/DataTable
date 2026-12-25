using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAppoint : GamePlayerCompAppointBase, IGamePlayerCompAppoint, IGamePlayerCompAppointBase, IGamePlayerComp, IGamePlayerAppointBase, IGamePlayerAppoint
{
	private IAppointDataContainer _0024uCb;

	private IGamePlayerCompBag _0024UCb;

	public GamePlayerCompAppoint(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024uCb = _0024NrB()._0024kRd() as IAppointDataContainer;
		_0024UCb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024YTd(int p1, int p2, List<int> p3, DateTime p4, int p5)
	{
		_0024mLB(p1, p2, p3, p4, p5);
	}

	public void _0024zTd()
	{
		_0024MLB();
	}

	public void _0024ZTd(GameFunctionType p1, bool p2)
	{
		_0024nLB(p1, p2);
	}

	public void _0024aud(GameFunctionType p1)
	{
		_0024NLB(p1);
	}

	public void _0024Aud(int p1)
	{
		_0024oLB(p1);
	}

	public void _0024bud(int p1)
	{
		_0024lLB(p1);
	}

	public void _0024Bud()
	{
		_0024OLB();
	}

	public void _0024cud(AppointCompleteInfo p1)
	{
		_0024UCb._0024Rud(p1.Rewards);
		_0024qLB(p1);
	}

	public AppointInfo _0024Cud()
	{
		return _0024uCb._0024Xte();
	}

	public int _0024dud()
	{
		return _0024uCb._0024Yte();
	}

	public int _0024Dud()
	{
		return _0024uCb._0024Zte();
	}

	public List<GameFunctionType> _0024eud()
	{
		return _0024uCb._0024ATe();
	}

	public GameFunctionType _0024Eud()
	{
		return _0024uCb._0024BTe();
	}
}
