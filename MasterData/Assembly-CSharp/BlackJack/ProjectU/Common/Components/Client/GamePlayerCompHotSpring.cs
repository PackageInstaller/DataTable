using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompHotSpring(IGamePlayerCompOwner _1) : GamePlayerCompHotSpringBase(_1), IGamePlayerCompHotSpring, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase, IGamePlayerHotSpring
{
	private IHotSpringDataContainer _0024MDb;

	private IGamePlayerCompBasicCtx _0024nDb;

	private IGamePlayerCompBag _0024NDb;

	private LinkedList<HotSpringBroadcastInfo> _0024oDb = new LinkedList<HotSpringBroadcastInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024MDb = _0024fQB()._0024OQd() as IHotSpringDataContainer;
		_0024nDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024NDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public int _0024DXd(int _1)
	{
		return _0024MDb._0024OAE(_1);
	}

	public HotSpringRoleInfo _0024eXd(int _1)
	{
		return _0024MDb._0024qAE(_1);
	}

	public int _0024EXd()
	{
		return _0024MDb._0024SAE();
	}

	public int _0024fXd()
	{
		return _0024MDb._0024tAE();
	}

	public IEnumerable<int> _0024FXd()
	{
		return _0024MDb._0024nED();
	}

	public void _0024gXd(int _1, int _1, List<int> _1)
	{
		_0024HYB(_1, _1, _1);
	}

	public void _0024GXd(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024iYB(_1, _1);
		if (_1 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024tce();
		if (configDataHotSpringGameInfo != null && _1 == configDataHotSpringGameInfo.ShowLevelId)
		{
			int score = _1.Score;
			if (score >= configDataHotSpringGameInfo.ShowMinScore && score <= configDataHotSpringGameInfo.ShowMaxScore)
			{
				HotSpringBroadcastInfo value = new HotSpringBroadcastInfo
				{
					UserId = _0024nDb._0024ojD(),
					Name = _0024nDb.GetName(),
					Score = score
				};
				_0024oDb.AddLast(value);
			}
		}
	}

	public void _0024hXd()
	{
		_0024IYB();
	}

	public void _0024HXd(int _1, int _1, List<BagItem> _1)
	{
		_0024NDb._0024Ptd(_1);
		_0024jYB(_1, _1);
	}

	public void _0024iXd(List<HotSpringBroadcastInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (HotSpringBroadcastInfo item in _1)
		{
			_0024oDb.AddLast(item);
		}
	}

	public bool _0024IXd()
	{
		return _0024oDb.Count > 0;
	}

	public HotSpringBroadcastInfo _0024jXd()
	{
		if (_0024oDb.Count == 0)
		{
			return null;
		}
		HotSpringBroadcastInfo value = _0024oDb.First.Value;
		_0024oDb.RemoveFirst();
		return value;
	}
}
