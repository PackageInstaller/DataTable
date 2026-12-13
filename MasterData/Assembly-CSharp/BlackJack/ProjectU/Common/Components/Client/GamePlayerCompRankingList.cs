using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRankingList(IGamePlayerCompOwner _1) : GamePlayerCompRankingListBase(_1), IGamePlayerCompRankingList, IGamePlayerCompRankingListBase, IGamePlayerComp, IGamePlayerRankingListBase, IGamePlayerRankingList
{
	private class CachedRankingListInfo
	{
		public DateTime m_expiredTime;

		public RankingListInfo m_rankingListInfo;
	}

	private IGamePlayerCompBasicCtx _0024Pcb;

	private readonly Dictionary<string, CachedRankingListInfo> _0024qcb = new Dictionary<string, CachedRankingListInfo>();

	private const float _0024Qcb = 300f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Pcb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public bool _0024AUd(string _1)
	{
		if (_0024qcb.ContainsKey(_1))
		{
			_0024qcb.Remove(_1);
			return true;
		}
		return false;
	}

	public void _0024bUd(RankingListInfo _1)
	{
		string key = RankingListHelper._0024vkb(_1.RankingListType, _1.P1);
		DateTime dateTime = _0024Pcb._0024Jpd();
		CachedRankingListInfo value = new CachedRankingListInfo
		{
			m_expiredTime = dateTime.AddSeconds(300.0),
			m_rankingListInfo = _1
		};
		_0024qcb.set_Item(key, value);
	}

	public RankingListInfo _0024BUd(string _1)
	{
		DateTime dateTime = _0024Pcb._0024Jpd();
		if (!_0024qcb.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (value.m_expiredTime <= dateTime)
		{
			_0024qcb.Remove(_1);
			return null;
		}
		return value.m_rankingListInfo;
	}
}
