using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class WorldMapDataSectionBase : DataSection
{
	public int m_curWorldId;

	public Dictionary<int, WorldInfo> m_worldId2Info = new Dictionary<int, WorldInfo>();

	public List<RandomEvent> m_randomEventInfos = new List<RandomEvent>();

	public List<ushort> m_randomEventTimeList = new List<ushort>();

	public ushort m_timeEventTotalCountToday;

	public Dictionary<RandomEventGroupType, ushort> m_generatedEventNum = new Dictionary<RandomEventGroupType, ushort>();

	public Dictionary<int, WayPointChapterInfo> m_chapterId2Info = new Dictionary<int, WayPointChapterInfo>();

	public List<int> m_completeEventIds = new List<int>();

	public Dictionary<int, WorldWayPointEventInfo> m_eventId2Info = new Dictionary<int, WorldWayPointEventInfo>();

	public Dictionary<int, int> m_worldGroupId2WorldIdInfo = new Dictionary<int, int>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_WorldMap;
	}
}
