using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompHotSpring(IGamePlayerCompOwner _1) : GamePlayerCompHotSpringBase(_1), IGamePlayerCompHotSpring, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase, IGamePlayerHotSpring
{
	private IHotSpringDataContainer _0024QBb;

	private IGamePlayerCompBasicCtx _0024rBb;

	private IGamePlayerCompBag _0024RBb;

	private LinkedList<HotSpringBroadcastInfo> _0024sBb = new LinkedList<HotSpringBroadcastInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024QBb = _0024kPB()._0024Lmd() as IHotSpringDataContainer;
		_0024rBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024RBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public int _0024zSd(int _1)
	{
		return _0024QBb._0024Uue(_1);
	}

	public HotSpringRoleInfo _0024ZSd(int _1)
	{
		return _0024QBb._0024wue(_1);
	}

	public int _0024atd()
	{
		return _0024QBb._0024Yue();
	}

	public int _0024Atd()
	{
		return _0024QBb._0024zue();
	}

	public IEnumerable<int> _0024btd()
	{
		return _0024QBb._0024PZd();
	}

	public void _0024Btd(int _1, int _1, List<int> _1)
	{
		_0024HXB(_1, _1, _1);
	}

	public void _0024ctd(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024iXB(_1, _1);
		if (_1 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024BxD();
		if (configDataHotSpringGameInfo != null && _1 == configDataHotSpringGameInfo.ShowLevelId)
		{
			int score = _1.Score;
			if (score >= configDataHotSpringGameInfo.ShowMinScore && score <= configDataHotSpringGameInfo.ShowMaxScore)
			{
				HotSpringBroadcastInfo value = new HotSpringBroadcastInfo
				{
					UserId = _0024rBb._0024PeD(),
					Name = _0024rBb.GetName(),
					Score = score
				};
				_0024sBb.AddLast(value);
			}
		}
	}

	public void _0024Ctd()
	{
		_0024IXB();
	}

	public void _0024dtd(int _1, int _1, List<BagItem> _1)
	{
		_0024RBb._0024LOd(_1);
		_0024jXB(_1, _1);
	}

	public void _0024Dtd(List<HotSpringBroadcastInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (HotSpringBroadcastInfo item in _1)
		{
			_0024sBb.AddLast(item);
		}
	}

	public bool _0024etd()
	{
		return _0024sBb.Count > 0;
	}

	public HotSpringBroadcastInfo _0024Etd()
	{
		if (_0024sBb.Count == 0)
		{
			return null;
		}
		HotSpringBroadcastInfo value = _0024sBb.First.Value;
		_0024sBb.RemoveFirst();
		return value;
	}
}
