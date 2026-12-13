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

	private IGamePlayerCompBasicCtx _0024meb;

	private readonly Dictionary<string, CachedRankingListInfo> _0024Meb = new Dictionary<string, CachedRankingListInfo>();

	private const float _0024neb = 300f;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024meb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		return true;
	}

	public bool _0024Kzd(string _1)
	{
		if (_0024Meb.ContainsKey(_1))
		{
			_0024Meb.Remove(_1);
			return true;
		}
		return false;
	}

	public void _0024lzd(RankingListInfo _1)
	{
		string key = RankingListHelper._0024Ykb(_1.RankingListType, _1.P1);
		DateTime dateTime = _0024meb._0024NTd();
		CachedRankingListInfo value = new CachedRankingListInfo
		{
			m_expiredTime = dateTime.AddSeconds(300.0),
			m_rankingListInfo = _1
		};
		_0024Meb.set_Item(key, value);
	}

	public RankingListInfo _0024Lzd(string _1)
	{
		DateTime dateTime = _0024meb._0024NTd();
		if (!_0024Meb.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (value.m_expiredTime <= dateTime)
		{
			_0024Meb.Remove(_1);
			return null;
		}
		return value.m_rankingListInfo;
	}
}
