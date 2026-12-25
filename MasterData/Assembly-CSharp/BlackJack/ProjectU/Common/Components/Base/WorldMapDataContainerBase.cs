using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WorldMapDataContainerBase : IWorldMapDataContainerBase, IEventDataContainer, IChapterDataContainer
{
	protected WorldMapDataSectionBase m_dsBase;

	public virtual void _0024kcE(WorldMapDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int _0024KcE(int p1)
	{
		return m_dsBase.m_worldId2Info.get_Item(p1).m_playerStayWayPointId;
	}

	public void _0024lcE(int p1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			DebugUtility._0024WDb("找不到路点配置信息:{0}", p1);
			return;
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (configDataWayPointChapterInfo == null)
		{
			DebugUtility._0024WDb("找不到路点{0}的章节{1}配置信息", p1, configDataWayPointInfo.Chapter);
			return;
		}
		int worldMapID = configDataWayPointChapterInfo.WorldMapID;
		if (!m_dsBase.m_worldId2Info.ContainsKey(worldMapID))
		{
			m_dsBase.m_worldId2Info.set_Item(worldMapID, new WorldInfo(worldMapID));
			m_dsBase._0024wHd();
		}
		if (m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId != p1)
		{
			m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024LcE()
	{
		return m_dsBase.m_curWorldId;
	}

	public void _0024mcE(int p1)
	{
		m_dsBase.m_curWorldId = p1;
		m_dsBase._0024wHd();
	}

	public Dictionary<int, WayPointChapterInfo> _0024OcE()
	{
		return m_dsBase.m_chapterId2Info;
	}

	public WayPointChapterInfo _0024PcE(int p1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(p1);
		}
		return null;
	}

	public List<int> _0024qcE()
	{
		return m_dsBase.m_completeEventIds;
	}

	public Dictionary<int, WorldWayPointEventInfo> _0024rcE()
	{
		return m_dsBase.m_eventId2Info;
	}

	public void _0024scE()
	{
		m_dsBase.m_completeEventIds.Clear();
		m_dsBase.m_eventId2Info.Clear();
		m_dsBase._0024wHd();
	}

	public WorldInfo _0024ScE(int p1)
	{
		if (m_dsBase.m_worldId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_worldId2Info.get_Item(p1);
		}
		return null;
	}

	public Dictionary<int, WorldInfo> _0024tcE()
	{
		return m_dsBase.m_worldId2Info;
	}

	public void _0024TcE(WorldInfo p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("添加的世界信息为null");
			return;
		}
		m_dsBase.m_worldId2Info.set_Item(p1.m_id, p1);
		m_dsBase._0024wHd();
	}

	public void _0024vcE(RandomEvent p1)
	{
		if (p1 != null)
		{
			DebugUtility._0024VDb("dc add random event point:{0} event:{1}", p1.WayPointId, p1.EventId);
			m_dsBase.m_randomEventInfos.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public RandomEvent _0024VcE(int p1, int p2)
	{
		return m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent) => randomEvent.WayPointId == p1 && randomEvent.EventId == p2);
	}

	public List<RandomEvent> _0024wcE()
	{
		return m_dsBase.m_randomEventInfos;
	}

	public void _0024WcE()
	{
		if (m_dsBase.m_randomEventInfos.Count > 0)
		{
			m_dsBase.m_randomEventInfos.Clear();
			m_dsBase._0024wHd();
		}
	}

	public void _0024xcE(List<ushort> p1)
	{
		m_dsBase.m_randomEventTimeList = p1;
		m_dsBase.m_randomEventTimeList.Sort();
		m_dsBase._0024wHd();
	}

	public List<ushort> _0024XcE()
	{
		return m_dsBase.m_randomEventTimeList;
	}

	public void _0024RcE(int p1)
	{
		if (Math.Min(p1, m_dsBase.m_randomEventTimeList.Count) > 0)
		{
			m_dsBase.m_randomEventTimeList.RemoveRange(0, p1);
			m_dsBase._0024wHd();
		}
	}

	public int _0024YcE()
	{
		return m_dsBase.m_timeEventTotalCountToday;
	}

	public int _0024zcE(RandomEventGroupType p1)
	{
		return m_dsBase.m_generatedEventNum.get_Item(p1);
	}

	public void _0024ycE(ushort p1)
	{
		m_dsBase.m_timeEventTotalCountToday = p1;
		m_dsBase._0024wHd();
	}

	public virtual void _0024EmE()
	{
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.IntegerTime, (ushort)0);
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.Action, (ushort)0);
		m_dsBase._0024wHd();
	}

	public void _0024ZcE(int p1)
	{
		if (m_dsBase.m_completeEventIds.Contains(p1))
		{
			m_dsBase.m_completeEventIds.Remove(p1);
			m_dsBase.m_eventId2Info.Remove(p1);
			m_dsBase._0024wHd();
		}
	}

	public int _0024aCE(int p1)
	{
		if (m_dsBase.m_worldGroupId2WorldIdInfo.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024ACE(int p1, int p2)
	{
		m_dsBase.m_worldGroupId2WorldIdInfo.set_Item(p1, p2);
		m_dsBase._0024wHd();
	}

	public void _0024ucE(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (configDataWorldMapInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in configDataWorldMapInfo.ChapterId2Info)
		{
			if (m_dsBase.m_chapterId2Info.ContainsKey(item.Key))
			{
				m_dsBase.m_chapterId2Info.get_Item(item.Key).OnceUnlock = false;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024UcE(int p1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (configDataWorldMapInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in configDataWorldMapInfo.ChapterId2Info)
		{
			if (m_dsBase.m_chapterId2Info.ContainsKey(item.Key))
			{
				m_dsBase.m_chapterId2Info.get_Item(item.Key).IsCompleted = false;
			}
		}
		m_dsBase._0024wHd();
	}

	public WorldWayPointEventInfo _0024QcE(int p1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_eventId2Info.get_Item(p1);
		}
		return null;
	}

	public bool _0024fmE(int p1, int p2)
	{
		if (!m_dsBase.m_completeEventIds.Contains(p1))
		{
			return false;
		}
		if (p2 == 0)
		{
			return true;
		}
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return false;
		}
		byte b = (byte)(1 << p2);
		return (m_dsBase.m_eventId2Info.get_Item(p1).SelectIndexMask & b) > 0;
	}

	public bool _0024FmE(int p1, int p2)
	{
		if (!m_dsBase.m_completeEventIds.Contains(p1))
		{
			return false;
		}
		if (p2 == 0)
		{
			return true;
		}
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return false;
		}
		return m_dsBase.m_eventId2Info.get_Item(p1).LastSelectIndex == p2;
	}

	public void _0024gmE(int p1, int p2)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			m_dsBase.m_eventId2Info.set_Item(p1, new WorldWayPointEventInfo(p1));
		}
		p2 = Math.Min(int.MaxValue, p2);
		m_dsBase.m_eventId2Info.get_Item(p1).TotalCompletedTimes = p2;
		m_dsBase._0024wHd();
	}

	public int _0024GmE(int p1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_eventId2Info.get_Item(p1).TotalCompletedTimes;
		}
		if (!m_dsBase.m_completeEventIds.Contains(p1))
		{
			return 0;
		}
		return 1;
	}

	public void _0024hmE(int p1, int p2)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			m_dsBase.m_eventId2Info.set_Item(p1, new WorldWayPointEventInfo(p1));
		}
		p2 = Math.Min(int.MaxValue, p2);
		m_dsBase.m_eventId2Info.get_Item(p1).DailyCompleteTimes = p2;
		m_dsBase._0024wHd();
	}

	public int _0024HmE(int p1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_eventId2Info.get_Item(p1).DailyCompleteTimes;
		}
		if (!m_dsBase.m_completeEventIds.Contains(p1))
		{
			return 0;
		}
		return 1;
	}

	public void _0024imE(int p1)
	{
		if (!m_dsBase.m_completeEventIds.Contains(p1))
		{
			m_dsBase.m_completeEventIds.Add(p1);
			m_dsBase._0024wHd();
			DebugUtility._0024VDb("Complete way point event id:" + p1);
		}
	}

	public void _0024ImE(int p1, int p2)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			m_dsBase.m_eventId2Info.set_Item(p1, new WorldWayPointEventInfo(p1));
		}
		if (p2 > 7)
		{
			DebugUtility._0024WDb("完成事件的选选个不能超过7 eventId:" + p1);
			p2 = 7;
		}
		byte b = (byte)(1 << p2);
		m_dsBase.m_eventId2Info.get_Item(p1).SelectIndexMask |= b;
		m_dsBase.m_eventId2Info.get_Item(p1).LastSelectIndex = (byte)p2;
		m_dsBase._0024wHd();
	}

	public int _0024McE(int p1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return 0;
		}
		return m_dsBase.m_eventId2Info.get_Item(p1).LastSelectIndex;
	}

	public void _0024jmE(int p1, DateTime p2)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			m_dsBase.m_eventId2Info.set_Item(p1, new WorldWayPointEventInfo(p1));
		}
		m_dsBase.m_eventId2Info.get_Item(p1).LastCompleteTime = p2;
		m_dsBase._0024wHd();
	}

	public DateTime _0024JmE(int p1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_eventId2Info.get_Item(p1).LastCompleteTime;
		}
		return DateTime.MinValue;
	}

	public int _0024kmE(int p1)
	{
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventGroupInfo(p1);
		if (configDataWayPointEventGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int eventId in configDataWayPointEventGroupInfo.EventIds)
		{
			if (m_dsBase.m_eventId2Info.ContainsKey(eventId))
			{
				num += m_dsBase.m_eventId2Info.get_Item(eventId).TotalCompletedTimes;
			}
		}
		return num;
	}

	public int _0024KmE(int p1)
	{
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventGroupInfo(p1);
		if (configDataWayPointEventGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int eventId in configDataWayPointEventGroupInfo.EventIds)
		{
			if (m_dsBase.m_eventId2Info.ContainsKey(eventId))
			{
				num += m_dsBase.m_eventId2Info.get_Item(eventId).DailyCompleteTimes;
			}
		}
		return num;
	}

	public void _0024lmE(int p1, int p2)
	{
		RandomEvent randomEvent = m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent2) => randomEvent2.WayPointId == p1 && randomEvent2.EventId == p2);
		if (randomEvent != null)
		{
			m_dsBase.m_randomEventInfos.Remove(randomEvent);
			m_dsBase._0024wHd();
		}
		DebugUtility._0024VDb("RemoveRandomEvent point:{0} event:{1}", p1, p2);
	}

	public bool _0024ncE(int p1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			return false;
		}
		return m_dsBase.m_chapterId2Info.get_Item(p1).IsCompleted;
	}

	public void _0024NcE(int p1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			m_dsBase.m_chapterId2Info.set_Item(p1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(p1).ChapterId = p1;
		}
		m_dsBase.m_chapterId2Info.get_Item(p1).IsCompleted = true;
		m_dsBase._0024wHd();
	}

	public bool _0024LmE(int p1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(p1).OnceUnlock;
		}
		return false;
	}

	public void _0024ocE(int p1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			m_dsBase.m_chapterId2Info.set_Item(p1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(p1).ChapterId = p1;
		}
		m_dsBase.m_chapterId2Info.get_Item(p1).OnceUnlock = true;
		m_dsBase._0024wHd();
	}

	public bool _0024mmE(int p1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(p1).IsRewardReceived;
		}
		return false;
	}

	public void _0024pcE(int p1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(p1))
		{
			m_dsBase.m_chapterId2Info.set_Item(p1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(p1).ChapterId = p1;
		}
		m_dsBase.m_chapterId2Info.get_Item(p1).IsRewardReceived = true;
		m_dsBase._0024wHd();
	}
}
