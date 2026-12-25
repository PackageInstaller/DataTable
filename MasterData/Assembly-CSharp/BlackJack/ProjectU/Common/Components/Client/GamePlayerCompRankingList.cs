using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRankingList(IGamePlayerCompOwner p1) : GamePlayerCompRankingListBase(p1), IGamePlayerCompRankingList, IGamePlayerCompRankingListBase, IGamePlayerComp, IGamePlayerRankingListBase, IGamePlayerRankingList
{
	private class CachedRankingListInfo
	{
		public DateTime m_expiredTime;

		public RankingListInfo m_rankingListInfo;
	}

	private IGamePlayerCompBasicCtx _0024JEb;

	private readonly Dictionary<string, CachedRankingListInfo> _0024kEb = new Dictionary<string, CachedRankingListInfo>();

	private const float _0024KEb = 300f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024JEb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public bool _0024MaD(string p1)
	{
		if (_0024kEb.ContainsKey(p1))
		{
			_0024kEb.Remove(p1);
			return true;
		}
		return false;
	}

	public void _0024naD(RankingListInfo p1)
	{
		string key = RankingListHelper._0024Elb(p1.RankingListType, p1.P1);
		DateTime dateTime = _0024JEb._0024PUd();
		CachedRankingListInfo value = new CachedRankingListInfo
		{
			m_expiredTime = dateTime.AddSeconds(300.0),
			m_rankingListInfo = p1
		};
		_0024kEb.set_Item(key, value);
	}

	public RankingListInfo _0024NaD(string p1)
	{
		DateTime dateTime = _0024JEb._0024PUd();
		if (!_0024kEb.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (value.m_expiredTime <= dateTime)
		{
			_0024kEb.Remove(p1);
			return null;
		}
		return value.m_rankingListInfo;
	}
}
