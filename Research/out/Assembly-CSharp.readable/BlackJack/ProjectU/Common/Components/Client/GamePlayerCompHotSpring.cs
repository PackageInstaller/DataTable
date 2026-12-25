using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompHotSpring(IGamePlayerCompOwner p1) : GamePlayerCompHotSpringBase(p1), IGamePlayerCompHotSpring, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase, IGamePlayerHotSpring
{
	private IHotSpringDataContainer _0024keb;

	private IGamePlayerCompBasicCtx _0024Keb;

	private IGamePlayerCompBag _0024leb;

	private LinkedList<HotSpringBroadcastInfo> _0024Leb = new LinkedList<HotSpringBroadcastInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024keb = _0024NrB()._0024QRd() as IHotSpringDataContainer;
		_0024Keb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024leb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public int _0024FYd(int p1)
	{
		return _0024keb._0024DcE(p1);
	}

	public HotSpringRoleInfo _0024gYd(int p1)
	{
		return _0024keb._0024fcE(p1);
	}

	public int _0024GYd()
	{
		return _0024keb._0024HcE();
	}

	public int _0024hYd()
	{
		return _0024keb._0024icE();
	}

	public IEnumerable<int> _0024HYd()
	{
		return _0024keb._0024pFD();
	}

	public void _0024iYd(int p1, int p2, List<int> p3)
	{
		_0024tzB(p1, p2, p3);
	}

	public void _0024IYd(int p1, HotSpringGameStatisticInfo p2)
	{
		_0024TzB(p1, p2);
		if (p2 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024vde();
		if (configDataHotSpringGameInfo != null && p1 == configDataHotSpringGameInfo.ShowLevelId)
		{
			int score = p2.Score;
			if (score >= configDataHotSpringGameInfo.ShowMinScore && score <= configDataHotSpringGameInfo.ShowMaxScore)
			{
				HotSpringBroadcastInfo value = new HotSpringBroadcastInfo
				{
					UserId = _0024Keb._0024qkD(),
					Name = _0024Keb.GetName(),
					Score = score
				};
				_0024Leb.AddLast(value);
			}
		}
	}

	public void _0024jYd()
	{
		_0024uzB();
	}

	public void _0024JYd(int p1, int p2, List<BagItem> p3)
	{
		_0024leb._0024Rud(p3);
		_0024UzB(p1, p2);
	}

	public void _0024kYd(List<HotSpringBroadcastInfo> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (HotSpringBroadcastInfo item in p1)
		{
			_0024Leb.AddLast(item);
		}
	}

	public bool _0024KYd()
	{
		return _0024Leb.Count > 0;
	}

	public HotSpringBroadcastInfo _0024lYd()
	{
		if (_0024Leb.Count == 0)
		{
			return null;
		}
		HotSpringBroadcastInfo value = _0024Leb.First.Value;
		_0024Leb.RemoveFirst();
		return value;
	}
}
