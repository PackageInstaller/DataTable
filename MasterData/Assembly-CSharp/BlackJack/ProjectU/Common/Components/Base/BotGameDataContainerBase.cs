using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BotGameDataContainerBase : IBotGameDataContainerBase
{
	private BotGameDataSectionBase _0024OOb;

	public int NextAidLogIndex
	{
		get
		{
			return _0024OOb.m_nextAidLogIndex;
		}
		set
		{
			_0024OOb.m_nextAidLogIndex = value;
			_0024OOb._0024scd();
		}
	}

	public virtual void _0024BZd(BotGameDataSectionBase _1)
	{
		_0024OOb = _1;
	}

	public BotGameAidLogInfo _0024TNe(ulong _1)
	{
		if (!_0024OOb.m_instanceId2CacheIndex.ContainsKey(_1))
		{
			return null;
		}
		return _0024OOb.m_aidLogInfos._0024Anb(_0024OOb.m_instanceId2CacheIndex.get_Item(_1))?.Data;
	}

	public int _0024uNe()
	{
		return _0024OOb.m_instanceId2CacheIndex.Count;
	}

	public void _0024UNe(int _1, BotGameAidLogInfo _1)
	{
		UpdateCache<BotGameAidLogInfo> updateCache = _0024OOb.m_aidLogInfos._0024Anb(_1);
		_0024OOb.m_instanceId2CacheIndex.Remove(updateCache.Data.Id);
		_0024OOb.m_aidLogInfos._0024ZMb(_1, _1);
		_0024OOb.m_instanceId2CacheIndex.Add(_1.Id, _1);
		_0024OOb._0024scd();
	}

	public void _0024vNe(BotGameAidLogInfo _1)
	{
		int value = _0024OOb.m_aidLogInfos._0024yMb(_1);
		_0024OOb.m_instanceId2CacheIndex.Add(_1.Id, value);
		_0024OOb._0024scd();
	}

	public void _0024VNe(ulong _1)
	{
		_0024OOb.m_aidLogInfos._0024Anb(_0024OOb.m_instanceId2CacheIndex.get_Item(_1)).Dirty = true;
		_0024OOb._0024scd();
	}

	public List<BotGameAidLogInfo> _0024wNe()
	{
		List<BotGameAidLogInfo> list = _0024OOb.m_aidLogInfos._0024Bnb();
		list.Sort((BotGameAidLogInfo botGameAidLogInfo2, BotGameAidLogInfo botGameAidLogInfo) => botGameAidLogInfo.Id.CompareTo(botGameAidLogInfo2.Id));
		return list;
	}

	private int _0024IOc(BotGameAidLogInfo _1, BotGameAidLogInfo _1)
	{
		return _1.Id.CompareTo(_1.Id);
	}

	public BotGameGSEntryInfo _0024mNe(int _1)
	{
		BotGameGSEntryInfo value = null;
		_0024OOb.m_entryInfos.TryGetValue(_1, out value);
		return value;
	}

	public void _0024MNe(BotGameGSEntryInfo _1)
	{
		if (_1 != null)
		{
			_0024OOb.m_entryInfos.set_Item(_1.EntryId, _1);
			_0024OOb._0024scd();
		}
	}

	public void _0024nNe(int _1, BotGameDisplayInfo _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		botGameGSEntryInfo.IsJoin = true;
		botGameGSEntryInfo.DisplayInfo = _1;
		_0024OOb._0024scd();
	}

	public bool _0024NNe(int _1)
	{
		return _0024mNe(_1)?.IsJoin ?? false;
	}

	public void _0024oNe(int _1, List<CharSimplestInfo> _1)
	{
		if (_1 != null)
		{
			BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
			if (botGameGSEntryInfo != null)
			{
				botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Clear();
				botGameGSEntryInfo.DisplayInfo.FormationPosInfos.AddRange(_1);
				_0024OOb._0024scd();
			}
		}
	}

	public void _0024ONe(int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null && !botGameGSEntryInfo.IsSyncInstance)
		{
			botGameGSEntryInfo.IsSyncInstance = true;
			_0024OOb._0024scd();
		}
	}

	public void _0024pNe(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.MissionRewardGet.set_Item(_1, true);
			_0024OOb._0024scd();
		}
	}

	public void _0024PNe(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.BattleMissionRewardGet.set_Item(_1, true);
			_0024OOb._0024scd();
		}
	}

	public void _0024qNe(int _1, int _1, ulong _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < _1)
		{
			botGameGSEntryInfo.HisBattleScore = _1;
			botGameGSEntryInfo.HisReportId = _1;
			_0024OOb._0024scd();
		}
	}

	public void _0024QNe(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < _1)
		{
			botGameGSEntryInfo.HisBattleScore = _1;
			_0024OOb._0024scd();
		}
	}

	public void _0024rNe(int _1, int _1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024mNe(_1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.BattleRewardScore < _1)
		{
			botGameGSEntryInfo.BattleRewardScore = _1;
			_0024OOb._0024scd();
		}
	}

	public void _0024RNe(BotGameBottedInfo _1)
	{
		_0024OOb.CurBottedInfoRT = _1;
	}

	public BotGameBottedInfo _0024sNe()
	{
		return _0024OOb.CurBottedInfoRT;
	}

	public void _0024SNe(BotGameSeasonRedisInfo _1)
	{
		_0024OOb.CurSeasonInfoRT = _1;
	}

	public BotGameSeasonRedisInfo _0024tNe()
	{
		return _0024OOb.CurSeasonInfoRT;
	}
}
