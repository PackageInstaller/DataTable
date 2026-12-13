using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompAppoint : GamePlayerCompAppointBase, IGamePlayerCompAppoint, IGamePlayerCompAppointBase, IGamePlayerComp, IGamePlayerAppointBase, IGamePlayerAppoint
{
	private IAppointDataContainer _0024bAb;

	private IGamePlayerCompBag _0024BAb;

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
		_0024bAb = _0024kPB()._0024fmd() as IAppointDataContainer;
		_0024BAb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Sod(int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		_0024EkB(_1, _1, _1, _1, _1);
	}

	public void _0024tod()
	{
		_0024fkB();
	}

	public void _0024Tod(GameFunctionType _1, bool _1)
	{
		_0024FkB(_1, _1);
	}

	public void _0024uod(GameFunctionType _1)
	{
		_0024gkB(_1);
	}

	public void _0024Uod(int _1)
	{
		_0024GkB(_1);
	}

	public void _0024vod(int _1)
	{
		_0024DkB(_1);
	}

	public void _0024Vod()
	{
		_0024hkB();
	}

	public void _0024wod(AppointCompleteInfo _1)
	{
		_0024BAb._0024LOd(_1.Rewards);
		_0024IkB(_1);
	}

	public AppointInfo _0024Wod()
	{
		return _0024bAb._0024OLe();
	}

	public int _0024xod()
	{
		return _0024bAb._0024PLe();
	}

	public int _0024Xod()
	{
		return _0024bAb._0024QLe();
	}

	public List<GameFunctionType> _0024yod()
	{
		return _0024bAb._0024RLe();
	}

	public GameFunctionType _0024Yod()
	{
		return _0024bAb._0024SLe();
	}
}
