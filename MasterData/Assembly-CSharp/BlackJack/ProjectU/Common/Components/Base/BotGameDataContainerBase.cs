using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BotGameDataContainerBase : IBotGameDataContainerBase
{
	private BotGameDataSectionBase _0024lRb;

	public int NextAidLogIndex
	{
		get
		{
			return _0024lRb.m_nextAidLogIndex;
		}
		set
		{
			_0024lRb.m_nextAidLogIndex = value;
			_0024lRb._0024uGd();
		}
	}

	public virtual void _0024zeD(BotGameDataSectionBase _1)
	{
		_0024lRb = _1;
	}

	public BotGameAidLogInfo _0024Nue(ulong _1)
	{
		if (!_0024lRb.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			return null;
		}
		return _0024lRb.m_aidLogInfos._0024enb(_0024lRb.m_instanceId2CacheIndex.get_Item(_1))?.Data;
	}

	public int _0024oue()
	{
		return _0024lRb.m_instanceId2CacheIndex.Count;
	}

	public void _0024Oue(int _1, BotGameAidLogInfo _1)
	{
		UpdateCache<BotGameAidLogInfo> updateCache = _0024lRb.m_aidLogInfos._0024enb(_1);
		_0024lRb.m_instanceId2CacheIndex.Remove(updateCache.Data.Id);
		_0024lRb.m_aidLogInfos._0024dnb(_1, _1);
		_0024lRb.m_instanceId2CacheIndex.Add(_1.Id, _1);
		_0024lRb._0024uGd();
	}

	public void _0024pue(BotGameAidLogInfo _1)
	{
		int value = _0024lRb.m_aidLogInfos._0024Bnb(_1);
		_0024lRb.m_instanceId2CacheIndex.Add(_1.Id, value);
		_0024lRb._0024uGd();
	}

	public void _0024Pue(ulong _1)
	{
		_0024lRb.m_aidLogInfos._0024enb(_0024lRb.m_instanceId2CacheIndex.get_Item(_1)).Dirty = true;
		_0024lRb._0024uGd();
	}

	public List<BotGameAidLogInfo> _0024que()
	{
		List<BotGameAidLogInfo> list = _0024lRb.m_aidLogInfos._0024fnb();
		list.Sort((BotGameAidLogInfo botGameAidLogInfo2, BotGameAidLogInfo botGameAidLogInfo) => botGameAidLogInfo.Id.CompareTo(botGameAidLogInfo2.Id));
		return list;
	}

	private int _0024ASc(BotGameAidLogInfo _1, BotGameAidLogInfo _1)
	{
		return _1.Id.CompareTo(_1.Id);
	}

	public BotGameGSEntryInfo _0024gue(int _1)
	{
		BotGameGSEntryInfo value = null;
		_0024lRb.m_entryInfos.TryGetValue(_1, out value);
		return value;
	}

	public void _0024Gue(BotGameGSEntryInfo _1)
	{
		if (_1 != null)
		{
			_0024lRb.m_entryInfos.set_Item(_1.EntryId, _1);
			_0024lRb._0024uGd();
		}
	}

	public void _0024hue(int _1, BotGameDisplayInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		botGameGSEntryInfo.IsJoin = true;
		botGameGSEntryInfo.DisplayInfo = _1;
		_0024lRb._0024uGd();
	}

	public bool _0024Hue(int _1)
	{
		return _0024gue(_1)?.IsJoin ?? false;
	}

	public void _0024iue(int _1, List<CharSimplestInfo> _1)
	{
		if (_1 != null)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
			if (botGameGSEntryInfo != null)
			{
				botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Clear();
				botGameGSEntryInfo.DisplayInfo.FormationPosInfos.AddRange(_1);
				_0024lRb._0024uGd();
			}
		}
	}

	public void _0024Iue(int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null && !botGameGSEntryInfo.IsSyncInstance)
		{
			botGameGSEntryInfo.IsSyncInstance = true;
			_0024lRb._0024uGd();
		}
	}

	public void _0024jue(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.MissionRewardGet.set_Item(_1, true);
			_0024lRb._0024uGd();
		}
	}

	public void _0024Jue(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.BattleMissionRewardGet.set_Item(_1, true);
			_0024lRb._0024uGd();
		}
	}

	public void _0024kue(int _1, int _1, ulong _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < _1)
		{
			botGameGSEntryInfo.HisBattleScore = _1;
			botGameGSEntryInfo.HisReportId = _1;
			_0024lRb._0024uGd();
		}
	}

	public void _0024Kue(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < _1)
		{
			botGameGSEntryInfo.HisBattleScore = _1;
			_0024lRb._0024uGd();
		}
	}

	public void _0024lue(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024gue(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.BattleRewardScore < _1)
		{
			botGameGSEntryInfo.BattleRewardScore = _1;
			_0024lRb._0024uGd();
		}
	}

	public void _0024Lue(BotGameBottedInfo _1)
	{
		_0024lRb.CurBottedInfoRT = _1;
	}

	public BotGameBottedInfo _0024mue()
	{
		return _0024lRb.CurBottedInfoRT;
	}

	public void _0024Mue(BotGameSeasonRedisInfo _1)
	{
		_0024lRb.CurSeasonInfoRT = _1;
	}

	public BotGameSeasonRedisInfo _0024nue()
	{
		return _0024lRb.CurSeasonInfoRT;
	}
}
