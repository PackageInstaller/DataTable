using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BotGameDataContainerBase : IBotGameDataContainerBase
{
	private BotGameDataSectionBase _0024Hsb;

	public int NextAidLogIndex
	{
		get
		{
			return _0024Hsb.m_nextAidLogIndex;
		}
		set
		{
			_0024Hsb.m_nextAidLogIndex = value;
			_0024Hsb._0024wHd();
		}
	}

	public virtual void _0024bFD(BotGameDataSectionBase p1)
	{
		_0024Hsb = p1;
	}

	public BotGameAidLogInfo _0024CVe(ulong p1)
	{
		if (!_0024Hsb.m_instanceId2CacheIndex.ContainsKey(p1))
		{
			return null;
		}
		return _0024Hsb.m_aidLogInfos._0024kNb(_0024Hsb.m_instanceId2CacheIndex.get_Item(p1))?.Data;
	}

	public int _0024dVe()
	{
		return _0024Hsb.m_instanceId2CacheIndex.Count;
	}

	public void _0024DVe(int p1, BotGameAidLogInfo p2)
	{
		UpdateCache<BotGameAidLogInfo> updateCache = _0024Hsb.m_aidLogInfos._0024kNb(p1);
		_0024Hsb.m_instanceId2CacheIndex.Remove(updateCache.Data.Id);
		_0024Hsb.m_aidLogInfos._0024jNb(p1, p2);
		_0024Hsb.m_instanceId2CacheIndex.Add(p2.Id, p1);
		_0024Hsb._0024wHd();
	}

	public void _0024eVe(BotGameAidLogInfo p1)
	{
		int value = _0024Hsb.m_aidLogInfos._0024HNb(p1);
		_0024Hsb.m_instanceId2CacheIndex.Add(p1.Id, value);
		_0024Hsb._0024wHd();
	}

	public void _0024EVe(ulong p1)
	{
		_0024Hsb.m_aidLogInfos._0024kNb(_0024Hsb.m_instanceId2CacheIndex.get_Item(p1)).Dirty = true;
		_0024Hsb._0024wHd();
	}

	public List<BotGameAidLogInfo> _0024fVe()
	{
		List<BotGameAidLogInfo> list = _0024Hsb.m_aidLogInfos._0024lNb();
		list.Sort((BotGameAidLogInfo p1, BotGameAidLogInfo p2) => p2.Id.CompareTo(p1.Id));
		return list;
	}

	private int _0024Utc(BotGameAidLogInfo p1, BotGameAidLogInfo p2)
	{
		return p2.Id.CompareTo(p1.Id);
	}

	public BotGameGSEntryInfo _0024vve(int p1)
	{
		BotGameGSEntryInfo value = null;
		_0024Hsb.m_entryInfos.TryGetValue(p1, out value);
		return value;
	}

	public void _0024Vve(BotGameGSEntryInfo p1)
	{
		if (p1 != null)
		{
			_0024Hsb.m_entryInfos.set_Item(p1.EntryId, p1);
			_0024Hsb._0024wHd();
		}
	}

	public void _0024wve(int p1, BotGameDisplayInfo p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		botGameGSEntryInfo.IsJoin = true;
		botGameGSEntryInfo.DisplayInfo = p2;
		_0024Hsb._0024wHd();
	}

	public bool _0024Wve(int p1)
	{
		return _0024vve(p1)?.IsJoin ?? false;
	}

	public void _0024xve(int p1, List<CharSimplestInfo> p2)
	{
		if (p2 == null)
		{
			return;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo == null)
		{
			return;
		}
		botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Clear();
		botGameGSEntryInfo.DisplayInfo.FormationPosInfos.AddRange(p2);
		botGameGSEntryInfo.DisplayInfo.HiddenCharIds.RemoveAll((int num) => !p2.Exists((CharSimplestInfo charSimplestInfo) => charSimplestInfo.CharId == num));
		_0024Hsb._0024wHd();
	}

	public void _0024Xve(int p1)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null && !botGameGSEntryInfo.IsSyncInstance)
		{
			botGameGSEntryInfo.IsSyncInstance = true;
			_0024Hsb._0024wHd();
		}
	}

	public void _0024yve(int p1, int p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.MissionRewardGet.set_Item(p2, true);
			_0024Hsb._0024wHd();
		}
	}

	public void _0024Yve(int p1, int p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null)
		{
			botGameGSEntryInfo.BattleMissionRewardGet.set_Item(p2, true);
			_0024Hsb._0024wHd();
		}
	}

	public void _0024zve(int p1, int p2, ulong p3)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < p2)
		{
			botGameGSEntryInfo.HisBattleScore = p2;
			botGameGSEntryInfo.HisReportId = p3;
			_0024Hsb._0024wHd();
		}
	}

	public void _0024Zve(int p1, int p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.HisBattleScore < p2)
		{
			botGameGSEntryInfo.HisBattleScore = p2;
			_0024Hsb._0024wHd();
		}
	}

	public void _0024aVe(int p1, int p2)
	{
		BotGameGSEntryInfo botGameGSEntryInfo = _0024vve(p1);
		if (botGameGSEntryInfo != null && botGameGSEntryInfo.BattleRewardScore < p2)
		{
			botGameGSEntryInfo.BattleRewardScore = p2;
			_0024Hsb._0024wHd();
		}
	}

	public void _0024AVe(BotGameBottedInfo p1)
	{
		_0024Hsb.CurBottedInfoRT = p1;
	}

	public BotGameBottedInfo _0024bVe()
	{
		return _0024Hsb.CurBottedInfoRT;
	}

	public void _0024BVe(BotGameSeasonRedisInfo p1)
	{
		_0024Hsb.CurSeasonInfoRT = p1;
	}

	public BotGameSeasonRedisInfo _0024cVe()
	{
		return _0024Hsb.CurSeasonInfoRT;
	}
}
