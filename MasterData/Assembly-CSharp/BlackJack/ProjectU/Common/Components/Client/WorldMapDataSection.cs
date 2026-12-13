using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class WorldMapDataSection : WorldMapDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		WorldMapInfoDataSectionNtf worldMapInfoDataSectionNtf = _1 as WorldMapInfoDataSectionNtf;
		_0024Kcb((ushort)worldMapInfoDataSectionNtf.Version, (ushort)worldMapInfoDataSectionNtf.Version);
		m_curWorldId = (int)worldMapInfoDataSectionNtf.CurWorldId;
		m_completeEventIds.AddRange(worldMapInfoDataSectionNtf.CompletedEventIds);
		foreach (ProWayPointChapterInfo chapterInfo in worldMapInfoDataSectionNtf.ChapterInfos)
		{
			m_chapterId2Info.set_Item(chapterInfo.ChapterId, PBTransformer._0024LGB(chapterInfo));
		}
		foreach (ProWorldWayPointEventInfo eventInfo in worldMapInfoDataSectionNtf.EventInfos)
		{
			m_eventId2Info.set_Item(eventInfo.EventId, PBTransformer._0024MGB(eventInfo));
		}
		DebugUtility._0024qdb("InitFromPB random event ");
		foreach (ProRandomEvent randomEvent in worldMapInfoDataSectionNtf.RandomEvents)
		{
			m_randomEventInfos.Add(PBTransformer._0024JGB(randomEvent));
			DebugUtility._0024qdb("pointId:{0} eventId:{1}", randomEvent.WayPointId, randomEvent.EventId);
		}
		foreach (ProWorldInfo worldInfo in worldMapInfoDataSectionNtf.WorldInfos)
		{
			m_worldId2Info.set_Item(worldInfo.Id, PBTransformer._0024lGB(worldInfo));
		}
		foreach (ProDictionary worldGroupInfo in worldMapInfoDataSectionNtf.WorldGroupInfos)
		{
			m_worldGroupId2WorldIdInfo.set_Item(worldGroupInfo.Key, worldGroupInfo.Value);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_curWorldId = 0;
		m_randomEventInfos.Clear();
		m_completeEventIds.Clear();
		m_eventId2Info.Clear();
		m_chapterId2Info.Clear();
	}
}
