using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WorldMapDataContainerBase : IWorldMapDataContainerBase, IEventDataContainer, IChapterDataContainer
{
	protected WorldMapDataSectionBase m_dsBase;

	public virtual void _0024bUe(WorldMapDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int _0024BUe(int _1)
	{
		return m_dsBase.m_worldId2Info.get_Item(_1).m_playerStayWayPointId;
	}

	public void _0024cUe(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			DebugUtility._0024Pdb("找不到路点配置信息:{0}", _1);
			return;
		}
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
		if (configDataWayPointChapterInfo == null)
		{
			DebugUtility._0024Pdb("找不到路点{0}的章节{1}配置信息", _1, configDataWayPointInfo.Chapter);
			return;
		}
		int worldMapID = configDataWayPointChapterInfo.WorldMapID;
		if (!m_dsBase.m_worldId2Info.ContainsKey(worldMapID))
		{
			m_dsBase.m_worldId2Info.set_Item(worldMapID, new WorldInfo(worldMapID));
			m_dsBase._0024scd();
		}
		if (m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId != _1)
		{
			m_dsBase.m_worldId2Info.get_Item(worldMapID).m_playerStayWayPointId = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024CUe()
	{
		return m_dsBase.m_curWorldId;
	}

	public void _0024dUe(int _1)
	{
		m_dsBase.m_curWorldId = _1;
		m_dsBase._0024scd();
	}

	public Dictionary<int, WayPointChapterInfo> _0024FUe()
	{
		return m_dsBase.m_chapterId2Info;
	}

	public WayPointChapterInfo _0024GUe(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1);
		}
		return null;
	}

	public List<int> _0024hUe()
	{
		return m_dsBase.m_completeEventIds;
	}

	public Dictionary<int, WorldWayPointEventInfo> _0024iUe()
	{
		return m_dsBase.m_eventId2Info;
	}

	public void _0024jUe()
	{
		m_dsBase.m_completeEventIds.Clear();
		m_dsBase.m_eventId2Info.Clear();
		m_dsBase._0024scd();
	}

	public WorldInfo _0024JUe(int _1)
	{
		if (m_dsBase.m_worldId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_worldId2Info.get_Item(_1);
		}
		return null;
	}

	public Dictionary<int, WorldInfo> _0024kUe()
	{
		return m_dsBase.m_worldId2Info;
	}

	public void _0024KUe(WorldInfo _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("添加的世界信息为null");
			return;
		}
		m_dsBase.m_worldId2Info.set_Item(_1.m_id, _1);
		m_dsBase._0024scd();
	}

	public void _0024mUe(RandomEvent _1)
	{
		if (_1 != null)
		{
			DebugUtility._0024Odb("dc add random event point:{0} event:{1}", _1.WayPointId, _1.EventId);
			m_dsBase.m_randomEventInfos.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public RandomEvent _0024MUe(int _1, int _1)
	{
		return m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent) => randomEvent.WayPointId == _1 && randomEvent.EventId == _1);
	}

	public List<RandomEvent> _0024nUe()
	{
		return m_dsBase.m_randomEventInfos;
	}

	public void _0024NUe()
	{
		if (m_dsBase.m_randomEventInfos.Count > 0)
		{
			m_dsBase.m_randomEventInfos.Clear();
			m_dsBase._0024scd();
		}
	}

	public void _0024oUe(List<ushort> _1)
	{
		m_dsBase.m_randomEventTimeList = _1;
		m_dsBase.m_randomEventTimeList.Sort();
		m_dsBase._0024scd();
	}

	public List<ushort> _0024OUe()
	{
		return m_dsBase.m_randomEventTimeList;
	}

	public void _0024IUe(int _1)
	{
		if (Math.Min(_1, m_dsBase.m_randomEventTimeList.Count) > 0)
		{
			m_dsBase.m_randomEventTimeList.RemoveRange(0, _1);
			m_dsBase._0024scd();
		}
	}

	public int _0024PUe()
	{
		return m_dsBase.m_timeEventTotalCountToday;
	}

	public int _0024qUe(RandomEventGroupType _1)
	{
		return m_dsBase.m_generatedEventNum.get_Item(_1);
	}

	public void _0024pUe(ushort _1)
	{
		m_dsBase.m_timeEventTotalCountToday = _1;
		m_dsBase._0024scd();
	}

	public virtual void _0024WdE()
	{
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.IntegerTime, (ushort)0);
		m_dsBase.m_generatedEventNum.set_Item(RandomEventGroupType.Action, (ushort)0);
		m_dsBase._0024scd();
	}

	public void _0024QUe(int _1)
	{
		if (m_dsBase.m_completeEventIds.Contains(_1))
		{
			m_dsBase.m_completeEventIds.Remove(_1);
			m_dsBase.m_eventId2Info.Remove(_1);
			m_dsBase._0024scd();
		}
	}

	public int _0024rUe(int _1)
	{
		if (m_dsBase.m_worldGroupId2WorldIdInfo.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public void _0024RUe(int _1, int _1)
	{
		m_dsBase.m_worldGroupId2WorldIdInfo.set_Item(_1, _1);
		m_dsBase._0024scd();
	}

	public void _0024lUe(int _1)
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
		m_dsBase._0024scd();
	}

	public void _0024LUe(int _1)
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
		m_dsBase._0024scd();
	}

	public WorldWayPointEventInfo _0024HUe(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1);
		}
		return null;
	}

	public bool _0024xdE(int _1, int _1)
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

	public bool _0024XdE(int _1, int _1)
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

	public void _0024ydE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		_1 = Math.Min(int.MaxValue, _1);
		m_dsBase.m_eventId2Info.get_Item(_1).TotalCompletedTimes = _1;
		m_dsBase._0024scd();
	}

	public int _0024YdE(int _1)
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

	public void _0024zdE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		_1 = Math.Min(int.MaxValue, _1);
		m_dsBase.m_eventId2Info.get_Item(_1).DailyCompleteTimes = _1;
		m_dsBase._0024scd();
	}

	public int _0024ZdE(int _1)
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

	public void _0024aDE(int _1)
	{
		if (!m_dsBase.m_completeEventIds.Contains(_1))
		{
			m_dsBase.m_completeEventIds.Add(_1);
			m_dsBase._0024scd();
			DebugUtility._0024Odb("Complete way point event id:" + _1);
		}
	}

	public void _0024ADE(int _1, int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		if (_1 > 7)
		{
			DebugUtility._0024Pdb("完成事件的选选个不能超过7 eventId:" + _1);
			_1 = 7;
		}
		byte b = (byte)(1 << _1);
		m_dsBase.m_eventId2Info.get_Item(_1).SelectIndexMask |= b;
		m_dsBase.m_eventId2Info.get_Item(_1).LastSelectIndex = (byte)_1;
		m_dsBase._0024scd();
	}

	public int _0024DUe(int _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return 0;
		}
		return m_dsBase.m_eventId2Info.get_Item(_1).LastSelectIndex;
	}

	public void _0024bDE(int _1, DateTime _1)
	{
		if (!m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			m_dsBase.m_eventId2Info.set_Item(_1, new WorldWayPointEventInfo(_1));
		}
		m_dsBase.m_eventId2Info.get_Item(_1).LastCompleteTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024BDE(int _1)
	{
		if (m_dsBase.m_eventId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_eventId2Info.get_Item(_1).LastCompleteTime;
		}
		return DateTime.MinValue;
	}

	public int _0024cDE(int _1)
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

	public int _0024CDE(int _1)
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

	public void _0024dDE(int _1, int _1)
	{
		RandomEvent randomEvent = m_dsBase.m_randomEventInfos.Find((RandomEvent randomEvent2) => randomEvent2.WayPointId == _1 && randomEvent2.EventId == _1);
		if (randomEvent != null)
		{
			m_dsBase.m_randomEventInfos.Remove(randomEvent);
			m_dsBase._0024scd();
		}
		DebugUtility._0024Odb("RemoveRandomEvent point:{0} event:{1}", _1, _1);
	}

	public bool _0024eUe(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return false;
		}
		return m_dsBase.m_chapterId2Info.get_Item(_1).IsCompleted;
	}

	public void _0024EUe(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).IsCompleted = true;
		m_dsBase._0024scd();
	}

	public bool _0024DDE(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1).OnceUnlock;
		}
		return false;
	}

	public void _0024fUe(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).OnceUnlock = true;
		m_dsBase._0024scd();
	}

	public bool _0024eDE(int _1)
	{
		if (m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			return m_dsBase.m_chapterId2Info.get_Item(_1).IsRewardReceived;
		}
		return false;
	}

	public void _0024gUe(int _1)
	{
		if (!m_dsBase.m_chapterId2Info.ContainsKey(_1))
		{
			m_dsBase.m_chapterId2Info.set_Item(_1, new WayPointChapterInfo());
			m_dsBase.m_chapterId2Info.get_Item(_1).ChapterId = _1;
		}
		m_dsBase.m_chapterId2Info.get_Item(_1).IsRewardReceived = true;
		m_dsBase._0024scd();
	}
}
