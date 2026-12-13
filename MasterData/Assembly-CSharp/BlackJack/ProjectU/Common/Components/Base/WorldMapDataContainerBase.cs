using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WorldMapDataContainerBase : IWorldMapDataContainerBase, IEventDataContainer, IChapterDataContainer
{
	protected WorldMapDataSectionBase m_dsBase;

	public virtual void _0024vAE(WorldMapDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024VAE(int _1)
	{
		return m_dsBase.m_worldId2Info.get_Item(_1).m_playerStayWayPointId;
	}

	public void _0024wAE(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			DebugUtility._0024rdb("找不到路点配置信息:{0}", _1);
			return;
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (configDataWayPointChapterInfo == null)
		{
			DebugUtility._0024rdb("找不到路点{0}的章节{1}配置信息", _1, configDataWayPointInfo.Chapter);
			return;
		}
		int worldMapID = configDataWayPointChapterInfo.WorldMapID;
		if (!m_dsBase.m_worldId2Info.ContainsKey(worldMapID))
		{
			m_dsBase.m_worldId2Info.set_Item(worldMapID, new WorldInfo(worldMapID));
			m_dsBase._0024uGd();
		}
		if (m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId != _1)
		{
			m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId = _1;
			m_dsBase._0024uGd();
		}
	}

	public int _0024WAE()
	{
		return m_dsBase.m_curWorldId;
	}

	public void _0024xAE(int _1)
	{
		m_dsBase.m_curWorldId = _1;
		m_dsBase._0024uGd();
	}

	public Dictionary<int, WayPointChapterInfo> _0024ZAE()
	{
		return m_dsBase.m_chapterId2Info;
	}

	public WayPointChapterInfo _0024AbE(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1);
		}
		return null;
	}

	public List<int> _0024bbE()
	{
		return m_dsBase.m_completeEventIds;
	}

	public Dictionary<int, WorldWayPointEventInfo> _0024cbE()
	{
		return m_dsBase.m_eventId2Info;
	}

	public void _0024dbE()
	{
		m_dsBase.m_completeEventIds.Clear();
		m_dsBase.m_eventId2Info.Clear();
		m_dsBase._0024uGd();
	}

	public WorldInfo _0024DbE(int _1)
	{
		if (m_dsBase.m_worldId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_worldId2Info.get_Item(_1);
		}
		return null;
	}

	public Dictionary<int, WorldInfo> _0024ebE()
	{
		return m_dsBase.m_worldId2Info;
	}

	public void _0024EbE(WorldInfo _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("添加的世界信息为null");
			return;
		}
		m_dsBase.m_worldId2Info.set_Item(_1.m_id, _1);
		m_dsBase._0024uGd();
	}

	public void _0024gbE(RandomEvent _1)
	{
		if (_1 != null)
		{
			DebugUtility._0024qdb("dc add random event point:{0} event:{1}", _1.WayPointId, _1.EventId);
			m_dsBase.m_randomEventInfos.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public RandomEvent _0024GbE(int _1, int _1)
	{
		return m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent) => randomEvent.WayPointId == _1 && randomEvent.EventId == _1);
	}

	public List<RandomEvent> _0024hbE()
	{
		return m_dsBase.m_randomEventInfos;
	}

	public void _0024HbE()
	{
		if (m_dsBase.m_randomEventInfos.Count > 0)
		{
			m_dsBase.m_randomEventInfos.Clear();
			m_dsBase._0024uGd();
		}
	}

	public void _0024ibE(List<ushort> _1)
	{
		m_dsBase.m_randomEventTimeList = _1;
		m_dsBase.m_randomEventTimeList.Sort();
		m_dsBase._0024uGd();
	}

	public List<ushort> _0024IbE()
	{
		return m_dsBase.m_randomEventTimeList;
	}

	public void _0024CbE(int _1)
	{
		if (Math.Min(_1, m_dsBase.m_randomEventTimeList.Count) > 0)
		{
			m_dsBase.m_randomEventTimeList.RemoveRange(0, _1);
			m_dsBase._0024uGd();
		}
	}

	public int _0024JbE()
	{
		return m_dsBase.m_timeEventTotalCountToday;
	}

	public int _0024kbE(RandomEventGroupType _1)
	{
		return m_dsBase.m_generatedEventNum.get_Item(_1);
	}

	public void _0024jbE(ushort _1)
	{
		m_dsBase.m_timeEventTotalCountToday = _1;
		m_dsBase._0024uGd();
	}

	public virtual void _0024nKE()
	{
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.IntegerTime, (ushort)0);
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.Action, (ushort)0);
		m_dsBase._0024uGd();
	}

	public void _0024KbE(int _1)
	{
		if (m_dsBase.m_completeEventIds.Contains(_1))
		{
			m_dsBase.m_completeEventIds.Remove(_1);
			m_dsBase.m_eventId2Info.Remove(_1);
			m_dsBase._0024uGd();
		}
	}

	public int _0024lbE(int _1)
	{
		if (m_dsBase.m_worldGroupId2WorldIdInfo.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024LbE(int _1, int _1)
	{
		m_dsBase.m_worldGroupId2WorldIdInfo.set_Item(_1, _1);
		m_dsBase._0024uGd();
	}

	public void _0024fbE(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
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
		m_dsBase._0024uGd();
	}

	public void _0024FbE(int _1)
	{
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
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
		m_dsBase._0024uGd();
	}

	public WorldWayPointEventInfo _0024BbE(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1);
		}
		return null;
	}

	public bool _0024NKE(int _1, int _1)
	{
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			return false;
		}
		if (_1 == 0)
		{
			return true;
		}
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return false;
		}
		byte b = (byte)(1 << _1);
		return (m_dsBase.m_eventId2Info.get_Item(_1).SelectIndexMask & b) > 0;
	}

	public bool _0024oKE(int _1, int _1)
	{
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			return false;
		}
		if (_1 == 0)
		{
			return true;
		}
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return false;
		}
		return m_dsBase.m_eventId2Info.get_Item(_1).LastSelectIndex == _1;
	}

	public void _0024OKE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		_1 = Math.Min(int.MaxValue, _1);
		m_dsBase.m_eventId2Info.get_Item(_1).TotalCompletedTimes = _1;
		m_dsBase._0024uGd();
	}

	public int _0024pKE(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1).TotalCompletedTimes;
		}
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			return 0;
		}
		return 1;
	}

	public void _0024PKE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		_1 = Math.Min(int.MaxValue, _1);
		m_dsBase.m_eventId2Info.get_Item(_1).DailyCompleteTimes = _1;
		m_dsBase._0024uGd();
	}

	public int _0024qKE(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1).DailyCompleteTimes;
		}
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			return 0;
		}
		return 1;
	}

	public void _0024QKE(int _1)
	{
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			m_dsBase.m_completeEventIds.Add(_1);
			m_dsBase._0024uGd();
			DebugUtility._0024qdb("Complete way point event id:" + _1);
		}
	}

	public void _0024rKE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		if (_1 > 7)
		{
			DebugUtility._0024rdb("完成事件的选选个不能超过7 eventId:" + _1);
			_1 = 7;
		}
		byte b = (byte)(1 << _1);
		m_dsBase.m_eventId2Info.get_Item(_1).SelectIndexMask |= b;
		m_dsBase.m_eventId2Info.get_Item(_1).LastSelectIndex = (byte)_1;
		m_dsBase._0024uGd();
	}

	public int _0024XAE(int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return 0;
		}
		return m_dsBase.m_eventId2Info.get_Item(_1).LastSelectIndex;
	}

	public void _0024RKE(int _1, DateTime _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		m_dsBase.m_eventId2Info.get_Item(_1).LastCompleteTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024sKE(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1).LastCompleteTime;
		}
		return DateTime.MinValue;
	}

	public int _0024SKE(int _1)
	{
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventGroupInfo(_1);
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

	public int _0024tKE(int _1)
	{
		ConfigDataWayPointEventGroupInfo configDataWayPointEventGroupInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventGroupInfo(_1);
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

	public void _0024TKE(int _1, int _1)
	{
		RandomEvent randomEvent = m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent2) => randomEvent2.WayPointId == _1 && randomEvent2.EventId == _1);
		if (randomEvent != null)
		{
			m_dsBase.m_randomEventInfos.Remove(randomEvent);
			m_dsBase._0024uGd();
		}
		DebugUtility._0024qdb("RemoveRandomEvent point:{0} event:{1}", _1, _1);
	}

	public bool _0024yAE(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return false;
		}
		return m_dsBase.m_chapterId2Info.get_Item(_1).IsCompleted;
	}

	public void _0024YAE(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).IsCompleted = true;
		m_dsBase._0024uGd();
	}

	public bool _0024uKE(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1).OnceUnlock;
		}
		return false;
	}

	public void _0024zAE(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).OnceUnlock = true;
		m_dsBase._0024uGd();
	}

	public bool _0024UKE(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1).IsRewardReceived;
		}
		return false;
	}

	public void _0024abE(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).IsRewardReceived = true;
		m_dsBase._0024uGd();
	}
}
